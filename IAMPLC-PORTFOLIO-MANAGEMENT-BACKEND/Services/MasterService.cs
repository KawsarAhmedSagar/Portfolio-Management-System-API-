using System.Data;
using Dapper;
using Oracle.ManagedDataAccess.Client;
using PortfolioManagement.DTOs;

namespace PortfolioManagement.Services
{
    /// <summary>
    /// Master Data (read-only): funds, companies, sectors from schema INVEST.
    /// Replaces the lists in the old AddFund / CompanyInformation pages and DropDownList.cs.
    /// </summary>
    public class MasterService
    {
        private readonly IConfiguration _configuration;

        public MasterService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private IDbConnection CreateInvestConnection()
        {
            return new OracleConnection(_configuration.GetConnectionString("InvestConnection"));
        }

        /// <param name="activeOnly">true = same filter as the old system (IS_F_CLOSE IS NULL AND BOID IS NOT NULL)</param>
        public async Task<IEnumerable<FundDto>> GetFundsAsync(bool activeOnly)
        {
            using var conn = CreateInvestConnection();

            var sql = @"
                SELECT TO_CHAR(F_CD)  AS FundCode,
                       F_NAME         AS FundName,
                       F_TYPE         AS FundType,
                       CUSTOMER       AS ClientCode,
                       BOID           AS Boid,
                       SL_BUY_COM_PCT AS CommissionPct,
                       IS_F_CLOSE     AS IsClosed
                FROM FUND
                WHERE BOID IS NOT NULL";

            if (activeOnly)
                sql += " AND IS_F_CLOSE IS NULL";

            sql += " ORDER BY F_CD";

            return await conn.QueryAsync<FundDto>(sql);
        }

        public async Task<IEnumerable<CompanyDto>> GetCompaniesAsync(string? sectorCode, string? search)
        {
            using var conn = CreateInvestConnection();

            var sql = @"
                SELECT TO_CHAR(C.COMP_CD)     AS CompCode,
                       C.COMP_NM              AS CompName,
                       C.INSTR_CD             AS DseCode,
                       C.CSEINSTR_CD          AS CseCode,
                       TO_CHAR(C.SECT_MAJ_CD) AS SectorCode,
                       S.SECT_MAJ_NM          AS SectorName,
                       C.CAT_TP               AS Category,
                       C.TRADE_METH           AS TradeMethod,
                       C.MARKETTYPE           AS MarketType,
                       C.FLAG                 AS Flag,
                       C.FC_VAL               AS FaceValue,
                       C.MLOT                 AS MarketLot,
                       C.NO_SHRS              AS NoOfShares,
                       C.PAID_CAP             AS PaidUpCapital,
                       C.AVG_RT               AS DseClose,
                       C.CSE_RT               AS CseClose,
                       C.ADC_RT               AS AveragePrice,
                       C.RT_UPD_DT            AS PriceDate
                FROM COMP C
                LEFT JOIN SECT_MAJ S ON S.SECT_MAJ_CD = C.SECT_MAJ_CD
                WHERE 1 = 1";

            var p = new DynamicParameters();

            if (!string.IsNullOrWhiteSpace(sectorCode))
            {
                sql += " AND TO_CHAR(C.SECT_MAJ_CD) = :SectorCode";
                p.Add("SectorCode", sectorCode.Trim());
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                sql += @" AND (UPPER(C.COMP_NM) LIKE :Search
                               OR UPPER(C.INSTR_CD) LIKE :Search
                               OR UPPER(C.CSEINSTR_CD) LIKE :Search
                               OR TO_CHAR(C.COMP_CD) = :Code)";
                p.Add("Search", "%" + search.Trim().ToUpper() + "%");
                p.Add("Code", search.Trim());
            }

            sql += " ORDER BY C.COMP_NM";

            return await conn.QueryAsync<CompanyDto>(sql, p);
        }

        public async Task<IEnumerable<SectorDto>> GetSectorsAsync()
        {
            using var conn = CreateInvestConnection();

            return await conn.QueryAsync<SectorDto>(@"
                SELECT TO_CHAR(S.SECT_MAJ_CD) AS SectorCode,
                       S.SECT_MAJ_NM          AS SectorName,
                       (SELECT COUNT(*) FROM COMP C WHERE C.SECT_MAJ_CD = S.SECT_MAJ_CD) AS CompanyCount
                FROM SECT_MAJ S
                ORDER BY S.SECT_MAJ_NM");
        }
    }
}
