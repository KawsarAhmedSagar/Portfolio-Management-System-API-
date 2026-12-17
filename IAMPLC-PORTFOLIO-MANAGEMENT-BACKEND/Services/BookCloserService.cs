using System.Data;
using Dapper;
using Oracle.ManagedDataAccess.Client;
using PortfolioManagement.DTOs;

namespace PortfolioManagement.Services
{
    /// <summary>
    /// Book Closer Entry (old UI/BookCloserEntry.aspx) on INVEST.BOOK_CL.
    /// Search = latest row for COMP_CD + FY (ORDER BY RECORD_DT DESC); Save = insert; Update = by COMP_CD + FY.
    /// </summary>
    public class BookCloserService
    {
        private readonly IConfiguration _configuration;

        public BookCloserService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private IDbConnection CreateConnection()
        {
            return new OracleConnection(_configuration.GetConnectionString("InvestConnection"));
        }

        private const string SelectSql = @"
            SELECT B.COMP_CD, C.COMP_NM, TO_CHAR(B.FY) AS FY, B.RECORD_DT, B.BOOK_TO, B.AGM,
                   B.BONUS, B.CASH, B.""RIGHT"" AS RIGHT, B.RIGHT_APPR_DT, B.REMARKS,
                   TO_CHAR(B.POSTED) AS POSTED, B.PDATE, TO_CHAR(B.DIVI_RECEIVAABLE) AS DIVI_RECEIVAABLE, B.ENTRY_DATE
            FROM BOOK_CL B
            LEFT JOIN COMP C ON C.COMP_CD = B.COMP_CD";

        // 1️⃣ Company dropdown (old FillCompanyNameDropDownList)
        public async Task<IEnumerable<CompanyDropdownDto>> GetCompanyDropdownAsync()
        {
            using var conn = CreateConnection();
            return await conn.QueryAsync<CompanyDropdownDto>("SELECT COMP_CD, COMP_NM FROM COMP ORDER BY COMP_NM");
        }

        // 2️⃣ Search - latest row for company + financial year (old searchButton_Click)
        public async Task<BookClDto?> SearchAsync(long compCd, string fy)
        {
            using var conn = CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<BookClDto>(SelectSql + @"
                WHERE B.COMP_CD = :COMP_CD AND TRIM(B.FY) = :FY
                ORDER BY B.RECORD_DT DESC",
                new { COMP_CD = compCd, FY = fy.Trim() });
        }

        // 3️⃣ All book closers of a company (history under the form)
        public async Task<IEnumerable<BookClDto>> GetByCompanyAsync(long compCd)
        {
            using var conn = CreateConnection();
            return await conn.QueryAsync<BookClDto>(SelectSql + @"
                WHERE B.COMP_CD = :COMP_CD
                ORDER BY B.RECORD_DT DESC NULLS LAST",
                new { COMP_CD = compCd });
        }

        // Same rules as the old fnCheckSearch / fnCheckInput
        private static void Validate(BookClDto dto)
        {
            if (dto.COMP_CD <= 0) throw new Exception("Please Select a Company Name.");
            if (string.IsNullOrWhiteSpace(dto.FY)) throw new Exception("Please Enter Financial year.");
            if (dto.RECORD_DT == null) throw new Exception("Please Insert Record Date.");
            if (dto.AGM == null)
                throw new Exception("Please Insert AGM Date. If AGM Date is not available then AGM Date will be Same as Record Date.");
            if (dto.BONUS == null && dto.CASH == null) throw new Exception("Please Insert Stock/Cash Dividend Rate.");
        }

        private static string? Text(string? v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();

        private static object ToParams(BookClDto dto) => new
        {
            dto.COMP_CD,
            FY = dto.FY!.Trim(),
            RECORD_DT = dto.RECORD_DT?.Date,
            BOOK_TO = dto.BOOK_TO?.Date,
            AGM = dto.AGM?.Date,
            dto.BONUS,
            dto.CASH,
            RIGHT_VAL = dto.RIGHT,
            RIGHT_APPR_DT = dto.RIGHT_APPR_DT?.Date,
            REMARKS = Text(dto.REMARKS),
            POSTED = Text(dto.POSTED),
            PDATE = dto.PDATE?.Date,
            DIVI_RECEIVAABLE = Text(dto.DIVI_RECEIVAABLE)
        };

        // 4️⃣ Save (old InsertData) - ENTRY_DATE = today
        public async Task<BookClDto?> InsertAsync(BookClDto dto)
        {
            Validate(dto);
            using var conn = CreateConnection();

            // Update works on COMP_CD + FY, so a second row for the same pair would be updated together.
            var exists = await conn.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM BOOK_CL WHERE COMP_CD = :COMP_CD AND TRIM(FY) = :FY",
                new { dto.COMP_CD, FY = dto.FY!.Trim() });
            if (exists > 0)
                throw new Exception("Book closer for this company and financial year already exists. Use Search, then Update.");

            await conn.ExecuteAsync(@"
                INSERT INTO BOOK_CL
                    (COMP_CD, FY, RECORD_DT, BOOK_TO, BONUS, RIGHT_APPR_DT, ""RIGHT"", CASH, AGM,
                     REMARKS, POSTED, PDATE, DIVI_RECEIVAABLE, ENTRY_DATE)
                VALUES
                    (:COMP_CD, :FY, :RECORD_DT, :BOOK_TO, :BONUS, :RIGHT_APPR_DT, :RIGHT_VAL, :CASH, :AGM,
                     :REMARKS, :POSTED, :PDATE, :DIVI_RECEIVAABLE, TRUNC(SYSDATE))",
                ToParams(dto));

            return await SearchAsync(dto.COMP_CD, dto.FY!);
        }

        // 5️⃣ Update (old updateButton_Click) - WHERE COMP_CD + FY; empty fields become NULL
        public async Task<BookClDto?> UpdateAsync(BookClDto dto)
        {
            Validate(dto);
            using var conn = CreateConnection();

            var rows = await conn.ExecuteAsync(@"
                UPDATE BOOK_CL SET
                    RECORD_DT = :RECORD_DT,
                    BOOK_TO = :BOOK_TO,
                    BONUS = :BONUS,
                    RIGHT_APPR_DT = :RIGHT_APPR_DT,
                    ""RIGHT"" = :RIGHT_VAL,
                    CASH = :CASH,
                    AGM = :AGM,
                    REMARKS = :REMARKS,
                    POSTED = :POSTED,
                    PDATE = :PDATE,
                    DIVI_RECEIVAABLE = :DIVI_RECEIVAABLE
                WHERE COMP_CD = :COMP_CD AND TRIM(FY) = :FY",
                ToParams(dto));

            if (rows == 0) throw new Exception("No book closer found for this company and financial year.");
            return await SearchAsync(dto.COMP_CD, dto.FY!);
        }
    }
}
