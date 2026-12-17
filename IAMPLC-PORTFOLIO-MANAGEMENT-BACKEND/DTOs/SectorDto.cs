namespace PortfolioManagement.DTOs
{
    // INVEST.SECT_MAJ
    public class SectorDto
    {
        public string SectorCode { get; set; } = string.Empty; // SECT_MAJ_CD
        public string? SectorName { get; set; }                // SECT_MAJ_NM
        public int CompanyCount { get; set; }                  // number of companies in COMP
    }
}
