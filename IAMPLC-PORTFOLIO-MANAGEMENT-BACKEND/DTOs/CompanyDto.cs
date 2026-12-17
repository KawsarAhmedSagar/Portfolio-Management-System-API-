namespace PortfolioManagement.DTOs
{
    // INVEST.COMP (+ SECT_MAJ name)
    public class CompanyDto
    {
        public string CompCode { get; set; } = string.Empty;   // COMP_CD
        public string? CompName { get; set; }                  // COMP_NM
        public string? DseCode { get; set; }                   // INSTR_CD
        public string? CseCode { get; set; }                   // CSEINSTR_CD
        public string? SectorCode { get; set; }                // SECT_MAJ_CD
        public string? SectorName { get; set; }                // SECT_MAJ.SECT_MAJ_NM
        public string? Category { get; set; }                  // CAT_TP
        public string? TradeMethod { get; set; }               // TRADE_METH
        public string? MarketType { get; set; }                // MARKETTYPE
        public string? Flag { get; set; }                      // FLAG (D = delisted)
        public decimal? FaceValue { get; set; }                // FC_VAL
        public decimal? MarketLot { get; set; }                // MLOT
        public decimal? NoOfShares { get; set; }               // NO_SHRS
        public decimal? PaidUpCapital { get; set; }            // PAID_CAP
        public decimal? DseClose { get; set; }                 // AVG_RT (DSE closing price)
        public decimal? CseClose { get; set; }                 // CSE_RT
        public decimal? AveragePrice { get; set; }             // ADC_RT (DSE/CSE average)
        public DateTime? PriceDate { get; set; }               // RT_UPD_DT
    }
}
