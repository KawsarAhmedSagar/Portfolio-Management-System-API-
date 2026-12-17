namespace PortfolioManagement.DTOs
{
    /// <summary>
    /// One row of INVEST.BOOK_CL (old UI/BookCloserEntry.aspx). Property names = column names.
    /// JSON: comP_CD, comP_NM, fy, recorD_DT, booK_TO, agm, bonus, cash, right, righT_APPR_DT,
    ///       remarks, posted, pdate, divI_RECEIVAABLE, entrY_DATE
    /// </summary>
    public class BookClDto
    {
        public long COMP_CD { get; set; }
        public string? COMP_NM { get; set; }
        public string? FY { get; set; }
        public DateTime? RECORD_DT { get; set; }
        public DateTime? BOOK_TO { get; set; }
        public DateTime? AGM { get; set; }
        public decimal? BONUS { get; set; }          // Stock %
        public decimal? CASH { get; set; }           // Cash %
        public decimal? RIGHT { get; set; }
        public DateTime? RIGHT_APPR_DT { get; set; }
        public string? REMARKS { get; set; }
        public string? POSTED { get; set; }          // Is Posted?
        public DateTime? PDATE { get; set; }         // Posted Date
        public string? DIVI_RECEIVAABLE { get; set; } // Is Receive? (column name spelled as in the DB)
        public DateTime? ENTRY_DATE { get; set; }
    }
}
