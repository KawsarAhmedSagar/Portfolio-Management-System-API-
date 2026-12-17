namespace PortfolioManagement.DTOs
{
    // Property names = FUND column names (Fixed Income Receivable style).
    // JSON names: f_CD, f_NAME, f_TYPE, iS_F_CLOSE, customer, boid, sL_BUY_COM_PCT, comP_CD

    /// <summary>One row of INVEST.FUND as shown/edited on Fund Entry (old UI/FundEntry.aspx + AddFund.aspx).</summary>
    public class FundEntryDto
    {
        public int F_CD { get; set; }
        public string? F_NAME { get; set; }
        public string? F_TYPE { get; set; }
        public string? IS_F_CLOSE { get; set; }
        public string? CUSTOMER { get; set; }
        public string? BOID { get; set; }
        public decimal? SL_BUY_COM_PCT { get; set; }
        public long? COMP_CD { get; set; }
    }

    /// <summary>Values already used in FUND, for the Fund Type and Fund Close dropdowns.</summary>
    public class FundEntryOptionsDto
    {
        public List<string> F_TYPES { get; set; } = new();
        public List<string> IS_F_CLOSE_VALUES { get; set; } = new();
    }
}
