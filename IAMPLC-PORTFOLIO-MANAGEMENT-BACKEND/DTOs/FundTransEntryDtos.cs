namespace PortfolioManagement.DTOs
{
    // Property names = FUND_TRANS_HB column names (Fixed Income Receivable style).
    // JSON: vcH_DT, stocK_EX, f_CD, comP_CD, traN_TP, vcH_NO, nO_SHARE, amount, amT_AFT_COM, recorD_DT

    /// <summary>Request from the Fund Transaction Entry form (old UI/FundTransactionEntry.aspx).</summary>
    public class FundTransEntryInsertDto
    {
        public DateTime VCH_DT { get; set; }          // Howla Date
        public string? STOCK_EX { get; set; }         // A = ALL, D = DSE, C = CSE
        public int F_CD { get; set; }
        public long COMP_CD { get; set; }
        public string? TRAN_TP { get; set; }          // B, C, S, R, I, N
        public string? VCH_NO { get; set; }
        public decimal NO_SHARE { get; set; }
        public decimal? AMOUNT { get; set; }
        public decimal? AMT_AFT_COM { get; set; }
        public DateTime? RECORD_DT { get; set; }      // Bonus only
    }

    /// <summary>A FUND_TRANS_HB row shown under the form.</summary>
    public class FundTransEntryRowDto
    {
        public DateTime VCH_DT { get; set; }
        public int F_CD { get; set; }
        public string? F_NAME { get; set; }
        public long COMP_CD { get; set; }
        public string? COMP_NM { get; set; }
        public string? TRAN_TP { get; set; }
        public string? STOCK_EX { get; set; }
        public string? VCH_NO { get; set; }
        public decimal? NO_SHARE { get; set; }
        public decimal? RATE { get; set; }
        public decimal? AMOUNT { get; set; }
        public decimal? AMT_AFT_COM { get; set; }
        public DateTime? SETTLE_DT { get; set; }
        public string? IS_SETTLED { get; set; }
        public string? IS_CREDIT { get; set; }
        public DateTime? RECORD_DT { get; set; }
        public string? OP_NAME { get; set; }
    }

    public class FundDropdownDto
    {
        public int F_CD { get; set; }
        public string? F_NAME { get; set; }
    }

    public class CompanyDropdownDto
    {
        public long COMP_CD { get; set; }
        public string? COMP_NM { get; set; }
    }
}
