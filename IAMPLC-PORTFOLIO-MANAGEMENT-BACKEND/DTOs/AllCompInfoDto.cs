namespace PortfolioManagement.DTOs
{
    /// <summary>
    /// One company for All Company Info (old UI/AllCompInfo.aspx).
    /// Property names = COMP / SECT_MAJ column names (Fixed Income Receivable style).
    /// Codes are read as text so any column type works.
    /// </summary>
    public class AllCompInfoDto
    {
        public long COMP_CD { get; set; }
        public string? COMP_NM { get; set; }
        public string? SECT_MAJ_CD { get; set; }
        public string? SECT_MAJ_NM { get; set; }
        public string? INSTR_CD { get; set; }
        public string? CAT_TP { get; set; }
        public decimal? ATHO_CAP { get; set; }
        public decimal? PAID_CAP { get; set; }
        public decimal? NO_SHRS { get; set; }
        public decimal? FC_VAL { get; set; }
        public string? TRADE_METH { get; set; }
        public string? FLAG { get; set; }
        public string? MARKETTYPE { get; set; }
        public decimal? AVG_RT { get; set; }
        public DateTime? RT_UPD_DT { get; set; }
        public decimal? ADC_RT { get; set; }
        public decimal? DSE_HIGH { get; set; }
        public decimal? DSE_OPEN { get; set; }
        public decimal? DSE_LOW { get; set; }
        public string? ISADD_HOWLACHARGE_DSE { get; set; }
        public decimal? ADD_HOWLACHARGE_AMTDSE { get; set; }
        public string? EXCEP_BUYSL_COMPCT_DSE { get; set; }
    }
}
