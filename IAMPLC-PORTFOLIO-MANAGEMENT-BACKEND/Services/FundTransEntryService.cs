using System.Data;
using Dapper;
using Oracle.ManagedDataAccess.Client;
using PortfolioManagement.DTOs;

namespace PortfolioManagement.Services
{
    /// <summary>
    /// Fund Transaction Entry (old UI/FundTransactionEntry.aspx): one manual row into FUND_TRANS_HB.
    /// Same rules as the old saveButton_Click:
    ///  - Duplicate = same F_CD + COMP_CD + VCH_DT + NO_SHARE  -> "Duplicate not allowed"
    ///  - STOCK_EX = 'A': C -> settled on VCH_DT, IS_SETTLED Y, IS_CREDIT N
    ///                    S -> settled on VCH_DT, IS_SETTLED Y, IS_CREDIT Y
    ///                    others -> SETTLE_DT NULL, IS_SETTLED N, IS_CREDIT N
    ///  - B (bonus): STOCK_EX must be 'A'; amount/rate 0; refused if a row with the same
    ///    F_CD + COMP_CD + RECORD_DT exists ("Bonus already posted.")
    ///  - I (IPO): after insert, COMP.AVG_RT = CSE_RT = ADC_RT = rate
    ///  - RATE = AMOUNT / NO_SHARE, OP_NAME = login user
    /// </summary>
    public class FundTransEntryService
    {
        private readonly IConfiguration _configuration;

        public FundTransEntryService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private IDbConnection CreateConnection()
        {
            return new OracleConnection(_configuration.GetConnectionString("InvestConnection"));
        }

        // Some databases (older/test copies) have no SETTLE_DT / IS_SETTLED / IS_CREDIT in FUND_TRANS_HB.
        // Checked once per backend run; those columns are then read/written only when they exist.
        private static bool? _hasSettleColumns;

        private static async Task<bool> HasSettleColumnsAsync(IDbConnection conn, IDbTransaction? tran = null)
        {
            if (_hasSettleColumns.HasValue) return _hasSettleColumns.Value;
            var count = await conn.ExecuteScalarAsync<int>(@"
                SELECT COUNT(DISTINCT COLUMN_NAME) FROM ALL_TAB_COLUMNS
                WHERE TABLE_NAME = 'FUND_TRANS_HB'
                  AND OWNER IN (USER, 'INVEST')
                  AND COLUMN_NAME IN ('SETTLE_DT', 'IS_SETTLED', 'IS_CREDIT')", transaction: tran);
            _hasSettleColumns = count == 3;
            return _hasSettleColumns.Value;
        }

        private static readonly string[] TranTypes = { "B", "C", "S", "R", "I", "N" };
        private static readonly string[] Exchanges = { "A", "D", "C" };

        // 1️⃣ Fund dropdown - same as old FundNameDropDownList (running funds with BO ID)
        public async Task<IEnumerable<FundDropdownDto>> GetFundDropdownAsync()
        {
            using var conn = CreateConnection();
            return await conn.QueryAsync<FundDropdownDto>(@"
                SELECT F_CD, F_NAME FROM FUND
                WHERE TRIM(IS_F_CLOSE) IS NULL AND TRIM(BOID) IS NOT NULL   -- TRIM: a blank space counts as empty
                ORDER BY F_CD");
        }

        // 2️⃣ Company dropdown - same as old FillCompanyNameDropDownList
        public async Task<IEnumerable<CompanyDropdownDto>> GetCompanyDropdownAsync()
        {
            using var conn = CreateConnection();
            return await conn.QueryAsync<CompanyDropdownDto>(@"
                SELECT COMP_CD, COMP_NM FROM COMP ORDER BY COMP_NM");
        }

        // 3️⃣ Rows already in FUND_TRANS_HB for a date (optionally one fund)
        public async Task<IEnumerable<FundTransEntryRowDto>> GetByDateAsync(DateTime date, int? fCd)
        {
            using var conn = CreateConnection();
            var fundFilter = fCd.HasValue ? " AND T.F_CD = :F_CD" : "";
            var settleCols = await HasSettleColumnsAsync(conn)
                ? "T.SETTLE_DT, T.IS_SETTLED, T.IS_CREDIT"
                : "CAST(NULL AS DATE) AS SETTLE_DT, CAST(NULL AS VARCHAR2(1)) AS IS_SETTLED, CAST(NULL AS VARCHAR2(1)) AS IS_CREDIT";
            return await conn.QueryAsync<FundTransEntryRowDto>(@"
                SELECT T.VCH_DT, T.F_CD, F.F_NAME, T.COMP_CD, C.COMP_NM, T.TRAN_TP, T.STOCK_EX, T.VCH_NO,
                       T.NO_SHARE, T.RATE, T.AMOUNT, T.AMT_AFT_COM, " + settleCols + @",
                       T.RECORD_DT, T.OP_NAME
                FROM FUND_TRANS_HB T
                LEFT JOIN FUND F ON F.F_CD = T.F_CD
                LEFT JOIN COMP C ON C.COMP_CD = T.COMP_CD
                WHERE T.VCH_DT >= :D1 AND T.VCH_DT < :D2" + fundFilter + @"
                ORDER BY T.F_CD, C.COMP_NM, T.TRAN_TP",
                new { D1 = date.Date, D2 = date.Date.AddDays(1), F_CD = fCd });
        }

        // 4️⃣ Save
        public async Task<string> InsertAsync(FundTransEntryInsertDto dto, string userId)
        {
            // ---- validation (old fnCheckInput + server checks)
            var tranTp = (dto.TRAN_TP ?? "").Trim().ToUpperInvariant();
            var stockEx = (dto.STOCK_EX ?? "").Trim().ToUpperInvariant();

            if (dto.VCH_DT == default) throw new Exception("Please Insert Howla Date.");
            if (!Exchanges.Contains(stockEx)) throw new Exception("Please Select Stock Exchange.");
            if (dto.F_CD <= 0) throw new Exception("Please Select Fund Name.");
            if (dto.COMP_CD <= 0) throw new Exception("Please Select Company Name.");
            if (!TranTypes.Contains(tranTp)) throw new Exception("Please Select Transaction Type.");
            if (!string.IsNullOrWhiteSpace(dto.VCH_NO) && dto.VCH_NO.Trim().Length > 10)
                throw new Exception("Voucher No. can be at most 10 characters.");
            if (dto.NO_SHARE <= 0 || dto.NO_SHARE != Math.Floor(dto.NO_SHARE))
                throw new Exception("Please Enter No. of Shares (whole number).");

            decimal amount, amtAftCom, rate;
            if (tranTp == "B")
            {
                if (stockEx != "A") throw new Exception("Please Select Stock Exchange as ALL");
                if (dto.RECORD_DT == null) throw new Exception("Please Insert Record Date.");
                amount = 0; amtAftCom = 0; rate = 0;
            }
            else
            {
                if (dto.AMOUNT == null) throw new Exception("Please Enter Amount.");
                amount = dto.AMOUNT.Value;
                amtAftCom = dto.AMT_AFT_COM ?? amount;
                rate = amount / dto.NO_SHARE;
            }

            // ---- settlement flags (only when exchange = ALL, as before)
            DateTime? settleDt = null;
            string? isSettled = null, isCredit = null;
            if (stockEx == "A")
            {
                if (tranTp == "C") { settleDt = dto.VCH_DT.Date; isSettled = "Y"; isCredit = "N"; }
                else if (tranTp == "S") { settleDt = dto.VCH_DT.Date; isSettled = "Y"; isCredit = "Y"; }
                else { settleDt = null; isSettled = "N"; isCredit = "N"; }
            }

            var d1 = dto.VCH_DT.Date;
            var d2 = d1.AddDays(1);
            var vchNo = string.IsNullOrWhiteSpace(dto.VCH_NO) ? null : dto.VCH_NO.Trim();
            var opName = userId.Length > 20 ? userId.Substring(0, 20) : userId;   // OP_NAME is VARCHAR2(20)
            DateTime? recordDt = tranTp == "B" ? dto.RECORD_DT!.Value.Date : null;

            using var conn = CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                // ---- duplicate (old IsDuplicateBonusRightEntry)
                var dup = await conn.ExecuteScalarAsync<int>(@"
                    SELECT COUNT(*) FROM FUND_TRANS_HB
                    WHERE F_CD = :F_CD AND COMP_CD = :COMP_CD
                      AND VCH_DT >= :D1 AND VCH_DT < :D2
                      AND NO_SHARE = :NO_SHARE",
                    new { dto.F_CD, dto.COMP_CD, D1 = d1, D2 = d2, dto.NO_SHARE }, tran);
                if (dup > 0) throw new Exception("Duplicate not allowed");

                // ---- bonus already posted for this record date?
                if (tranTp == "B")
                {
                    var r1 = dto.RECORD_DT!.Value.Date;
                    var posted = await conn.ExecuteScalarAsync<int>(@"
                        SELECT COUNT(*) FROM FUND_TRANS_HB
                        WHERE F_CD = :F_CD AND COMP_CD = :COMP_CD
                          AND RECORD_DT >= :R1 AND RECORD_DT < :R2",
                        new { dto.F_CD, dto.COMP_CD, R1 = r1, R2 = r1.AddDays(1) }, tran);
                    if (posted > 0) throw new Exception("Bonus already posted.");
                }

                var hasSettle = await HasSettleColumnsAsync(conn, tran);
                var insertSql = hasSettle
                    ? @"INSERT INTO FUND_TRANS_HB
                            (VCH_DT, STOCK_EX, F_CD, COMP_CD, TRAN_TP, NO_SHARE, AMOUNT, VCH_NO, RATE, AMT_AFT_COM,
                             SETTLE_DT, IS_SETTLED, IS_CREDIT, OP_NAME, RECORD_DT)
                        VALUES
                            (:VCH_DT, :STOCK_EX, :F_CD, :COMP_CD, :TRAN_TP, :NO_SHARE, :AMOUNT, :VCH_NO, :RATE, :AMT_AFT_COM,
                             :SETTLE_DT, :IS_SETTLED, :IS_CREDIT, :OP_NAME, :RECORD_DT)"
                    : @"INSERT INTO FUND_TRANS_HB
                            (VCH_DT, STOCK_EX, F_CD, COMP_CD, TRAN_TP, NO_SHARE, AMOUNT, VCH_NO, RATE, AMT_AFT_COM,
                             OP_NAME, RECORD_DT)
                        VALUES
                            (:VCH_DT, :STOCK_EX, :F_CD, :COMP_CD, :TRAN_TP, :NO_SHARE, :AMOUNT, :VCH_NO, :RATE, :AMT_AFT_COM,
                             :OP_NAME, :RECORD_DT)";

                object insertParams = hasSettle
                    ? new
                    {
                        VCH_DT = d1,
                        STOCK_EX = stockEx,
                        dto.F_CD,
                        dto.COMP_CD,
                        TRAN_TP = tranTp,
                        dto.NO_SHARE,
                        AMOUNT = amount,
                        VCH_NO = vchNo,
                        RATE = rate,
                        AMT_AFT_COM = amtAftCom,
                        SETTLE_DT = settleDt,
                        IS_SETTLED = isSettled,
                        IS_CREDIT = isCredit,
                        OP_NAME = opName,
                        RECORD_DT = recordDt
                    }
                    : new
                    {
                        VCH_DT = d1,
                        STOCK_EX = stockEx,
                        dto.F_CD,
                        dto.COMP_CD,
                        TRAN_TP = tranTp,
                        dto.NO_SHARE,
                        AMOUNT = amount,
                        VCH_NO = vchNo,
                        RATE = rate,
                        AMT_AFT_COM = amtAftCom,
                        OP_NAME = opName,
                        RECORD_DT = recordDt
                    };

                await conn.ExecuteAsync(insertSql, insertParams, tran);

                // ---- IPO: company price = IPO rate
                if (tranTp == "I")
                {
                    await conn.ExecuteAsync(@"
                        UPDATE COMP SET AVG_RT = :RATE, CSE_RT = :RATE2, ADC_RT = :RATE3
                        WHERE COMP_CD = :COMP_CD",
                        new { RATE = rate, RATE2 = rate, RATE3 = rate, dto.COMP_CD }, tran);
                }

                tran.Commit();
                return "Saved Successfully";
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
    }
}
