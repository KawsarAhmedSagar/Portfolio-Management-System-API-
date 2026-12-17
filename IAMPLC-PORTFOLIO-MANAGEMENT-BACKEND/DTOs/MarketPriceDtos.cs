namespace PortfolioManagement.DTOs
{
    // Property names follow the DB column names (Fixed Income Receivable style).

    /// <summary>One DSE row from DD-MMM-YYYY-DSE-MARKET-PRICE.xml matched to COMP.</summary>
    public class DseMarketPriceDto
    {
        public int SL { get; set; }
        public string TRADE_CODE { get; set; } = string.Empty;
        public long COMP_CD { get; set; }
        public string? COMP_NM { get; set; }
        public string? FLAG { get; set; }
        public decimal? OPEN { get; set; }
        public decimal? HIGH { get; set; }
        public decimal? LOW { get; set; }
        public decimal? CLOSE { get; set; }
        public string? skipReason { get; set; }
    }

    /// <summary>One CSE row from DD-MMM-YYYY-CSE-MARKET-PRICE.txt matched to COMP.</summary>
    public class CseMarketPriceDto
    {
        public int SL { get; set; }
        public string TRADE_CODE { get; set; } = string.Empty;
        public long COMP_CD { get; set; }
        public string? COMP_NM { get; set; }
        public string? FILE_COMP_NAME { get; set; }
        public string? FLAG { get; set; }
        public decimal? CLOSE { get; set; }
        public string? skipReason { get; set; }
    }

    public class MarketPriceFileResult<T>
    {
        public string FILE_NAME { get; set; } = string.Empty;
        public bool FILE_EXISTS { get; set; }
        public List<T> ROWS { get; set; } = new();
        public List<T> SKIPPED { get; set; } = new();
    }

    /// <summary>What has been done for a date (same checks as the old page).</summary>
    public class MarketPriceStatusDto
    {
        public bool DSE_SAVED { get; set; }        // MARKET_PRICE.DSE_RT exists for the date
        public bool CSE_SAVED { get; set; }        // MARKET_PRICE.CSE_RT exists for the date
        public bool AVG_SAVED { get; set; }        // MARKET_PRICE.AVG_RT exists for the date
        public int DSE_COMP_UPDATED { get; set; }  // COMP rows with RT_UPD_DT = date
        public int CSE_COMP_UPDATED { get; set; }  // COMP rows with CSE_DT = date
        public bool DSE_FILE_EXISTS { get; set; }
        public bool CSE_FILE_EXISTS { get; set; }
    }

    public class MarketPriceDateRequest
    {
        public DateTime MP_DATE { get; set; }
    }

    public class SaveMarketPriceResult
    {
        public int updatedCount { get; set; }
        public int skippedCount { get; set; }
        public string message { get; set; } = string.Empty;
    }

    public class FileUploadStatusDto
    {
        public string FILE_TYPE { get; set; } = string.Empty;
        public string CAPTION { get; set; } = string.Empty;
        public string FILE_NAME { get; set; } = string.Empty;
        public string EXT { get; set; } = string.Empty;
        public bool FILE_EXISTS { get; set; }
    }
}
