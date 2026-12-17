using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Dapper;
using Oracle.ManagedDataAccess.Client;
using PortfolioManagement.DTOs;
using PortfolioManagement.Helpers;

namespace PortfolioManagement.Services
{
    /// <summary>
    /// Market price update - same steps and checks as the old PortfolioMPUpdate.aspx:
    ///  1. DSE: read DSE XML, update COMP (RT_UPD_DT, AVG_RT = close, DSE_HIGH/LOW/OPEN). Delisted (FLAG='D') = 0.
    ///  2. CSE: read CSE TXT, update COMP (CSE_DT, CSE_RT = close). Delisted = 0.
    ///  3. Average: COMP.ADC_RT = ROUND((NVL(AVG_RT,CSE_RT)+NVL(CSE_RT,AVG_RT))/2,2), then
    ///     INSERT the day into MARKET_PRICE from COMP (VALID IS NULL).
    /// A step is blocked when MARKET_PRICE already holds that price for the date.
    /// </summary>
    public class MarketPriceService
    {
        private readonly IConfiguration _configuration;
        private readonly TradeFileStore _files;

        public MarketPriceService(IConfiguration configuration, TradeFileStore files)
        {
            _configuration = configuration;
            _files = files;
        }

        private IDbConnection CreateConnection()
        {
            return new OracleConnection(_configuration.GetConnectionString("InvestConnection"));
        }

        // =====================================================
        // 1️⃣ Status for a date
        // =====================================================
        public async Task<MarketPriceStatusDto> GetStatusAsync(DateTime date)
        {
            var d1 = date.Date;
            var d2 = d1.AddDays(1);
            using var conn = CreateConnection();

            var c = await conn.QueryFirstOrDefaultAsync<StatusCounts>(@"
                SELECT
                    (SELECT COUNT(*) FROM MARKET_PRICE WHERE TRAN_DATE >= :D1 AND TRAN_DATE < :D2 AND DSE_RT IS NOT NULL AND ROWNUM = 1) AS DSE_SAVED,
                    (SELECT COUNT(*) FROM MARKET_PRICE WHERE TRAN_DATE >= :D1 AND TRAN_DATE < :D2 AND CSE_RT IS NOT NULL AND ROWNUM = 1) AS CSE_SAVED,
                    (SELECT COUNT(*) FROM MARKET_PRICE WHERE TRAN_DATE >= :D1 AND TRAN_DATE < :D2 AND AVG_RT IS NOT NULL AND ROWNUM = 1) AS AVG_SAVED,
                    (SELECT COUNT(*) FROM COMP WHERE RT_UPD_DT >= :D1 AND RT_UPD_DT < :D2) AS DSE_COMP_UPDATED,
                    (SELECT COUNT(*) FROM COMP WHERE CSE_DT >= :D1 AND CSE_DT < :D2) AS CSE_COMP_UPDATED
                FROM DUAL",
                new { D1 = d1, D2 = d2 }) ?? new StatusCounts();

            var status = new MarketPriceStatusDto
            {
                DSE_SAVED = c.DSE_SAVED > 0,
                CSE_SAVED = c.CSE_SAVED > 0,
                AVG_SAVED = c.AVG_SAVED > 0,
                DSE_COMP_UPDATED = (int)c.DSE_COMP_UPDATED,
                CSE_COMP_UPDATED = (int)c.CSE_COMP_UPDATED
            };

            status.DSE_FILE_EXISTS = FileExists(TradeFileStore.DSE_PRICE, d1);
            status.CSE_FILE_EXISTS = FileExists(TradeFileStore.CSE_PRICE, d1);
            return status;
        }

        private class StatusCounts
        {
            public long DSE_SAVED { get; set; }
            public long CSE_SAVED { get; set; }
            public long AVG_SAVED { get; set; }
            public long DSE_COMP_UPDATED { get; set; }
            public long CSE_COMP_UPDATED { get; set; }
        }

        private bool FileExists(string fileType, DateTime date)
        {
            try { return _files.UseShare(() => File.Exists(_files.GetPath(fileType, date))); }
            catch { return false; }
        }

        private async Task<bool> IsSavedAsync(IDbConnection conn, DateTime date, string column, IDbTransaction? tran = null)
        {
            // column is one of the fixed names below, never user input
            var count = await conn.ExecuteScalarAsync<int>($@"
                SELECT COUNT(*) FROM MARKET_PRICE
                WHERE TRAN_DATE >= :D1 AND TRAN_DATE < :D2 AND {column} IS NOT NULL AND ROWNUM = 1",
                new { D1 = date.Date, D2 = date.Date.AddDays(1) }, tran);
            return count > 0;
        }

        private class CompRow
        {
            public long COMP_CD { get; set; }
            public string? COMP_NM { get; set; }
            public string? INSTR_CD { get; set; }
            public string? CSEINSTR_CD { get; set; }
            public string? FLAG { get; set; }
        }

        private async Task<List<CompRow>> GetCompaniesAsync(IDbConnection conn)
        {
            var rows = await conn.QueryAsync<CompRow>(@"
                SELECT COMP_CD, COMP_NM,
                       UPPER(TRIM(INSTR_CD))    AS INSTR_CD,
                       UPPER(TRIM(CSEINSTR_CD)) AS CSEINSTR_CD,
                       FLAG
                FROM COMP
                ORDER BY COMP_CD");
            return rows.ToList();
        }

        private static decimal? ToDecimal(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            var s = value.Trim().Replace(",", "");
            return decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var d) ? d : null;
        }

        private static string? Child(XElement e, string name) =>
            e.Elements().FirstOrDefault(x => string.Equals(x.Name.LocalName, name, StringComparison.OrdinalIgnoreCase))?.Value;

        // =====================================================
        // 2️⃣ DSE - read file (preview)
        // =====================================================
        public async Task<MarketPriceFileResult<DseMarketPriceDto>> ReadDseAsync(DateTime date)
        {
            var result = new MarketPriceFileResult<DseMarketPriceDto> { FILE_NAME = _files.GetFileName(TradeFileStore.DSE_PRICE, date) };

            var xmlText = _files.UseShare(() =>
            {
                var path = _files.GetPath(TradeFileStore.DSE_PRICE, date);
                return File.Exists(path) ? File.ReadAllText(path) : null;
            });
            if (xmlText == null) return result;
            result.FILE_EXISTS = true;

            // Same fix as the old page: escape a bare "&" so the XML can be read
            xmlText = Regex.Replace(xmlText, @"&(?!amp;|lt;|gt;|quot;|apos;)", "&amp;");
            var doc = XDocument.Parse(xmlText);

            using var conn = CreateConnection();
            var byDseCode = (await GetCompaniesAsync(conn))
                .Where(c => !string.IsNullOrEmpty(c.INSTR_CD))
                .GroupBy(c => c.INSTR_CD!)
                .ToDictionary(g => g.Key, g => g.First());

            int sl = 0;
            foreach (var e in doc.Descendants().Where(x => Child(x, "SecurityCode") != null))
            {
                var code = (Child(e, "SecurityCode") ?? "").Trim().ToUpperInvariant().Replace(".SC", "");
                var row = new DseMarketPriceDto
                {
                    TRADE_CODE = code,
                    OPEN = ToDecimal(Child(e, "Open")),
                    HIGH = ToDecimal(Child(e, "High")),
                    LOW = ToDecimal(Child(e, "Low")),
                    CLOSE = ToDecimal(Child(e, "Close")),
                };

                if (!byDseCode.TryGetValue(code, out var comp))
                {
                    row.skipReason = "Trading code not found in COMP (INSTR_CD)";
                    result.SKIPPED.Add(row);
                    continue;
                }
                row.COMP_CD = comp.COMP_CD;
                row.COMP_NM = comp.COMP_NM;
                row.FLAG = comp.FLAG;

                if (row.CLOSE == null)
                {
                    row.skipReason = "Close price is empty or not a number";
                    result.SKIPPED.Add(row);
                    continue;
                }

                row.SL = ++sl;
                result.ROWS.Add(row);
            }

            return result;
        }

        // =====================================================
        // 3️⃣ DSE - save to COMP
        // =====================================================
        public async Task<SaveMarketPriceResult> SaveDseAsync(DateTime date)
        {
            var d1 = date.Date;
            var file = await ReadDseAsync(d1);
            if (!file.FILE_EXISTS)
                throw new Exception($"DSE price file not found: {file.FILE_NAME}");
            if (file.ROWS.Count == 0)
                throw new Exception("No DSE price found on that date");

            using var conn = CreateConnection();
            conn.Open();

            if (await IsSavedAsync(conn, d1, "DSE_RT"))
                throw new Exception("Price already saved on that date");

            using var tran = conn.BeginTransaction();
            try
            {
                int updated = 0;
                foreach (var r in file.ROWS)
                {
                    bool delisted = r.FLAG == "D";
                    updated += await conn.ExecuteAsync(@"
                        UPDATE COMP SET
                            RT_UPD_DT = :MP_DATE,
                            AVG_RT    = :CLOSE,
                            DSE_HIGH  = NVL(:HIGH, DSE_HIGH),
                            DSE_LOW   = NVL(:LOW,  DSE_LOW),
                            DSE_OPEN  = NVL(:OPEN, DSE_OPEN)
                        WHERE COMP_CD = :COMP_CD",
                        new
                        {
                            MP_DATE = d1,
                            CLOSE = delisted ? 0 : r.CLOSE,
                            // blank in the file = column left as it is (old behaviour)
                            HIGH = r.HIGH == null ? (decimal?)null : (delisted ? 0 : r.HIGH),
                            LOW = r.LOW == null ? (decimal?)null : (delisted ? 0 : r.LOW),
                            OPEN = r.OPEN == null ? (decimal?)null : (delisted ? 0 : r.OPEN),
                            r.COMP_CD
                        }, tran);
                }

                tran.Commit();
                return new SaveMarketPriceResult
                {
                    updatedCount = updated,
                    skippedCount = file.SKIPPED.Count,
                    message = $"DSE price saved for {updated} compan{(updated == 1 ? "y" : "ies")}."
                };
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        // =====================================================
        // 4️⃣ CSE - read file (preview)
        //    Comma separated, first line = header; [1] name, [2] code, [7] close
        // =====================================================
        public async Task<MarketPriceFileResult<CseMarketPriceDto>> ReadCseAsync(DateTime date)
        {
            var result = new MarketPriceFileResult<CseMarketPriceDto> { FILE_NAME = _files.GetFileName(TradeFileStore.CSE_PRICE, date) };

            var lines = _files.UseShare(() =>
            {
                var path = _files.GetPath(TradeFileStore.CSE_PRICE, date);
                return File.Exists(path) ? File.ReadAllLines(path) : null;
            });
            if (lines == null) return result;
            result.FILE_EXISTS = true;

            using var conn = CreateConnection();
            var byCseCode = (await GetCompaniesAsync(conn))
                .Where(c => !string.IsNullOrEmpty(c.CSEINSTR_CD))
                .GroupBy(c => c.CSEINSTR_CD!)
                .ToDictionary(g => g.Key, g => g.First());

            int sl = 0;
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                var w = lines[i].Split(',');

                var row = new CseMarketPriceDto
                {
                    TRADE_CODE = w.Length > 2 ? w[2].Trim().ToUpperInvariant().Replace(".SC", "") : "",
                    FILE_COMP_NAME = w.Length > 1 ? w[1].Trim().ToUpperInvariant() : "",
                    CLOSE = w.Length > 7 ? ToDecimal(w[7]) : null
                };

                if (w.Length <= 7)
                {
                    row.skipReason = $"Line {i + 1}: fewer than 8 columns";
                    result.SKIPPED.Add(row);
                    continue;
                }
                if (!byCseCode.TryGetValue(row.TRADE_CODE, out var comp))
                {
                    row.skipReason = "Trading code not found in COMP (CSEINSTR_CD)";
                    result.SKIPPED.Add(row);
                    continue;
                }
                row.COMP_CD = comp.COMP_CD;
                row.COMP_NM = comp.COMP_NM;
                row.FLAG = comp.FLAG;

                if (row.CLOSE == null)
                {
                    row.skipReason = "Close price is empty or not a number";
                    result.SKIPPED.Add(row);
                    continue;
                }

                row.SL = ++sl;
                result.ROWS.Add(row);
            }

            return result;
        }

        // =====================================================
        // 5️⃣ CSE - save to COMP
        // =====================================================
        public async Task<SaveMarketPriceResult> SaveCseAsync(DateTime date)
        {
            var d1 = date.Date;
            var file = await ReadCseAsync(d1);
            if (!file.FILE_EXISTS)
                throw new Exception($"CSE price file not found: {file.FILE_NAME}");
            if (file.ROWS.Count == 0)
                throw new Exception("No CSE price found on that date");

            using var conn = CreateConnection();
            conn.Open();

            if (await IsSavedAsync(conn, d1, "CSE_RT"))
                throw new Exception("Price already saved on that date");

            using var tran = conn.BeginTransaction();
            try
            {
                int updated = 0;
                foreach (var r in file.ROWS)
                {
                    updated += await conn.ExecuteAsync(@"
                        UPDATE COMP SET
                            CSE_DT = :MP_DATE,
                            CSE_RT = :CLOSE
                        WHERE COMP_CD = :COMP_CD",
                        new { MP_DATE = d1, CLOSE = r.FLAG == "D" ? 0 : r.CLOSE, r.COMP_CD }, tran);
                }

                tran.Commit();
                return new SaveMarketPriceResult
                {
                    updatedCount = updated,
                    skippedCount = file.SKIPPED.Count,
                    message = $"CSE price saved for {updated} compan{(updated == 1 ? "y" : "ies")}."
                };
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        // =====================================================
        // 6️⃣ Average price + day's history row in MARKET_PRICE
        // =====================================================
        public async Task<SaveMarketPriceResult> SaveAverageAsync(DateTime date)
        {
            var d1 = date.Date;
            var d2 = d1.AddDays(1);

            using var conn = CreateConnection();
            conn.Open();

            // Old getCompUpdateStatus: some company has both DSE and CSE price for the date
            var bothUpdated = await conn.ExecuteScalarAsync<int>(@"
                SELECT COUNT(*) FROM COMP
                WHERE RT_UPD_DT >= :D1 AND RT_UPD_DT < :D2
                  AND CSE_DT    >= :D1 AND CSE_DT    < :D2
                  AND ROWNUM = 1",
                new { D1 = d1, D2 = d2 });
            if (bothUpdated == 0)
                throw new Exception("Save failed: market price is not updated (save DSE and CSE price first)");

            if (await IsSavedAsync(conn, d1, "AVG_RT"))
                throw new Exception("Price already averaged on that date");

            using var tran = conn.BeginTransaction();
            try
            {
                var averaged = await conn.ExecuteAsync(@"
                    UPDATE COMP
                    SET ADC_RT = ROUND((NVL(AVG_RT, CSE_RT) + NVL(CSE_RT, AVG_RT)) / 2, 2)
                    WHERE RT_UPD_DT >= :D1 AND RT_UPD_DT < :D2",
                    new { D1 = d1, D2 = d2 }, tran);

                var inserted = await conn.ExecuteAsync(@"
                    INSERT INTO MARKET_PRICE
                        (COMP_CD, TRAN_DATE, AVG_RT, DSE_RT, CSE_RT, CSE_DT, DSE_HIGH, DSE_LOW, DSE_OPEN)
                    SELECT COMP_CD, :TRAN_DATE, ADC_RT, AVG_RT, CSE_RT,
                           DECODE(CSE_DT, NULL, NULL, :CSE_DATE),
                           DSE_HIGH, DSE_LOW, DSE_OPEN
                    FROM COMP
                    WHERE VALID IS NULL",
                    new { TRAN_DATE = d1, CSE_DATE = d1 }, tran);

                tran.Commit();
                return new SaveMarketPriceResult
                {
                    updatedCount = inserted,
                    message = $"Average price calculated for {averaged} compan{(averaged == 1 ? "y" : "ies")}; {inserted} row(s) inserted into MARKET_PRICE."
                };
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
    }
}
