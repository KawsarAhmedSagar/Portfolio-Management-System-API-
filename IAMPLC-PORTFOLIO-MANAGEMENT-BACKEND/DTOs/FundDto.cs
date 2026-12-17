namespace PortfolioManagement.DTOs
{
    // INVEST.FUND
    public class FundDto
    {
        public string FundCode { get; set; } = string.Empty;   // F_CD
        public string? FundName { get; set; }                  // F_NAME
        public string? FundType { get; set; }                  // F_TYPE: O = open-end, C = close-end, empty = own fund
        public string? ClientCode { get; set; }                // CUSTOMER (broker client code)
        public string? Boid { get; set; }                      // BOID
        public decimal? CommissionPct { get; set; }            // SL_BUY_COM_PCT
        public string? IsClosed { get; set; }                  // IS_F_CLOSE (empty = active)
    }
}
