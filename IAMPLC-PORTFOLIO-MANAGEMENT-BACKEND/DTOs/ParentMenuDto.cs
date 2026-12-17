namespace PortfolioManagement.DTOs
{
    public class ParentMenuDto
    {
        public int ParentId { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public string? MenuLink { get; set; }
    }
}
