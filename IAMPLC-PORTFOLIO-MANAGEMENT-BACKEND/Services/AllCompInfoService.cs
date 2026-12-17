using System.Data;
using Dapper;
using Oracle.ManagedDataAccess.Client;
using PortfolioManagement.DTOs;

namespace PortfolioManagement.Services
{
    /// <summary>All Company Info (old UI/AllCompInfo.aspx) - read only, same SQL as GetAllCompInfo().</summary>
    public class AllCompInfoService
    {
        private readonly IConfiguration _configuration;

        public AllCompInfoService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private IDbConnection CreateConnection()
        {
            return new OracleConnection(_configuration.GetConnectionString("InvestConnection"));
        }

        public async Task<IEnumerable<AllCompInfoDto>> GetAllAsync()
        {
            using var conn = CreateConnection();
            return await conn.QueryAsync<AllCompInfoDto>(@"
                SELECT A.COMP_CD,
                       A.COMP_NM,
                       TO_CHAR(A.SECT_MAJ_CD)            AS SECT_MAJ_CD,
                       B.SECT_MAJ_NM,
                       A.INSTR_CD,
                       A.CAT_TP,
                       A.ATHO_CAP,
                       A.PAID_CAP,
                       A.NO_SHRS,
                       A.FC_VAL,
                       A.TRADE_METH,
                       A.FLAG,
                       A.MARKETTYPE,
                       A.AVG_RT,
                       A.RT_UPD_DT,
                       A.ADC_RT,
                       A.DSE_HIGH,
                       A.DSE_OPEN,
                       A.DSE_LOW,
                       TO_CHAR(A.ISADD_HOWLACHARGE_DSE)  AS ISADD_HOWLACHARGE_DSE,
                       A.ADD_HOWLACHARGE_AMTDSE,
                       TO_CHAR(A.EXCEP_BUYSL_COMPCT_DSE) AS EXCEP_BUYSL_COMPCT_DSE
                FROM COMP A
                INNER JOIN SECT_MAJ B ON A.SECT_MAJ_CD = B.SECT_MAJ_CD
                ORDER BY A.COMP_CD");
        }
    }
}
