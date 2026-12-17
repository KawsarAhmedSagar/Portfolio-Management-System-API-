using System.Data;
using Dapper;
using Oracle.ManagedDataAccess.Client;
using PortfolioManagement.DTOs;

namespace PortfolioManagement.Services
{
    /// <summary>
    /// Fund Entry (old UI/FundEntry.aspx list + UI/AddFund.aspx form) on INVEST.FUND.
    /// Same columns as the old InsertandUpdateFund:
    /// F_CD, F_NAME, COMP_CD, F_TYPE, IS_F_CLOSE, CUSTOMER, BOID, SL_BUY_COM_PCT.
    /// </summary>
    public class FundEntryService
    {
        private readonly IConfiguration _configuration;

        public FundEntryService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private IDbConnection CreateConnection()
        {
            return new OracleConnection(_configuration.GetConnectionString("InvestConnection"));
        }

        private const string SelectColumns = @"
            SELECT F_CD, F_NAME, F_TYPE, IS_F_CLOSE, CUSTOMER, BOID, SL_BUY_COM_PCT, COMP_CD
            FROM FUND";

        // 1️⃣ List - same filter as the old page
        public async Task<IEnumerable<FundEntryDto>> GetAllAsync()
        {
            using var conn = CreateConnection();
            return await conn.QueryAsync<FundEntryDto>(SelectColumns + @"
                WHERE BOID IS NOT NULL
                ORDER BY F_CD");
        }

        // 2️⃣ One fund (any fund with this code, so a new code can be checked too)
        public async Task<FundEntryDto?> GetByIdAsync(int fCd)
        {
            using var conn = CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<FundEntryDto>(SelectColumns + @"
                WHERE F_CD = :F_CD", new { F_CD = fCd });
        }

        // 3️⃣ Dropdown values already in FUND
        public async Task<FundEntryOptionsDto> GetOptionsAsync()
        {
            using var conn = CreateConnection();
            var types = await conn.QueryAsync<string>(@"
                SELECT DISTINCT TRIM(F_TYPE) FROM FUND WHERE F_TYPE IS NOT NULL ORDER BY 1");
            var closes = await conn.QueryAsync<string>(@"
                SELECT DISTINCT TRIM(IS_F_CLOSE) FROM FUND WHERE IS_F_CLOSE IS NOT NULL ORDER BY 1");
            return new FundEntryOptionsDto
            {
                F_TYPES = types.Where(t => !string.IsNullOrWhiteSpace(t)).ToList(),
                IS_F_CLOSE_VALUES = closes.Where(c => !string.IsNullOrWhiteSpace(c)).ToList()
            };
        }

        // Same rules as the old AddFund.aspx validator
        private static void Validate(FundEntryDto dto)
        {
            if (dto.F_CD <= 0 || dto.F_CD > 999)
                throw new Exception("Fund Code is required (number, maximum 3 digits).");
            if (string.IsNullOrWhiteSpace(dto.F_NAME))
                throw new Exception("Fund name is required.");
            if (string.IsNullOrWhiteSpace(dto.F_TYPE))
                throw new Exception("Please select a Fund Type.");
            if (string.IsNullOrWhiteSpace(dto.CUSTOMER))
                throw new Exception("Customer (trade) code is required.");
            if (string.IsNullOrWhiteSpace(dto.BOID))
                throw new Exception("BO ID is required.");
            if (dto.BOID.Trim().Length > 16)
                throw new Exception("BO ID can be at most 16 characters.");
            if (dto.SL_BUY_COM_PCT == null)
                throw new Exception("Sell buy commission is required.");
            if (dto.SL_BUY_COM_PCT < 0 || dto.SL_BUY_COM_PCT.Value.ToString(System.Globalization.CultureInfo.InvariantCulture).Length > 4)
                throw new Exception("Sell buy commission must be a number of at most 4 characters (e.g. 0.25).");
            if (dto.IS_F_CLOSE != null && dto.IS_F_CLOSE.Trim().Length > 1)
                throw new Exception("Fund close flag must be one character or empty.");
        }

        private static object ToParams(FundEntryDto dto) => new
        {
            dto.F_CD,
            F_NAME = dto.F_NAME!.Trim(),
            F_TYPE = dto.F_TYPE!.Trim(),
            IS_F_CLOSE = string.IsNullOrWhiteSpace(dto.IS_F_CLOSE) ? null : dto.IS_F_CLOSE.Trim(),
            CUSTOMER = dto.CUSTOMER!.Trim(),
            BOID = dto.BOID!.Trim(),
            dto.SL_BUY_COM_PCT,
            dto.COMP_CD
        };

        // 4️⃣ Add
        public async Task<FundEntryDto?> InsertAsync(FundEntryDto dto)
        {
            Validate(dto);
            using var conn = CreateConnection();

            var exists = await conn.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM FUND WHERE F_CD = :F_CD", new { dto.F_CD });
            if (exists > 0)
                throw new Exception("This fund is already available!");

            await conn.ExecuteAsync(@"
                INSERT INTO FUND
                    (F_CD, F_NAME, COMP_CD, F_TYPE, IS_F_CLOSE, CUSTOMER, BOID, SL_BUY_COM_PCT)
                VALUES
                    (:F_CD, :F_NAME, :COMP_CD, :F_TYPE, :IS_F_CLOSE, :CUSTOMER, :BOID, :SL_BUY_COM_PCT)",
                ToParams(dto));

            return await GetByIdAsync(dto.F_CD);
        }

        // 5️⃣ Update (fund code itself is not changed)
        public async Task<FundEntryDto?> UpdateAsync(int fCd, FundEntryDto dto)
        {
            dto.F_CD = fCd;
            Validate(dto);
            using var conn = CreateConnection();

            var rows = await conn.ExecuteAsync(@"
                UPDATE FUND SET
                    F_NAME = :F_NAME,
                    COMP_CD = :COMP_CD,
                    F_TYPE = :F_TYPE,
                    IS_F_CLOSE = :IS_F_CLOSE,
                    CUSTOMER = :CUSTOMER,
                    BOID = :BOID,
                    SL_BUY_COM_PCT = :SL_BUY_COM_PCT
                WHERE F_CD = :F_CD",
                ToParams(dto));

            if (rows == 0)
                throw new Exception($"Fund {fCd} not found.");

            return await GetByIdAsync(fCd);
        }
    }
}
