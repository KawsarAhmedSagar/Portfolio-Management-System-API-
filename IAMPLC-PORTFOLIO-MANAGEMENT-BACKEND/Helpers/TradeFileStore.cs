using System.Globalization;
using System.Net;

namespace PortfolioManagement.Helpers
{
    /// <summary>
    /// Daily exchange files on the trade share (appsettings FileLocations:TradeFile),
    /// same folders and names as the old PortfolioFileUpload.aspx:
    ///   DSE_PRICE\15-DEC-2026-DSE-MARKET-PRICE.xml
    ///   CSE_PRICE\15-DEC-2026-CSE-MARKET-PRICE.txt
    ///   TRADE_CUST_DSE\15-DEC-2026-DSE-ISTBROKER.txt
    ///   TRADE_CUST_DSE\15-DEC-2026-DSE-ISTBROKERXML.xml
    ///   TRADE_CUST_CSE\15-DEC-2026-CSE-ISTBROKER.txt
    /// </summary>
    public class TradeFileStore
    {
        public const string DSE_PRICE = "DSE_PRICE";
        public const string CSE_PRICE = "CSE_PRICE";
        public const string DSE_TRADE = "DSE_TRADE";
        public const string DSE_TRADE_XML = "DSE_TRADE_XML";
        public const string CSE_TRADE = "CSE_TRADE";

        // FILE_TYPE -> (folder, name suffix, allowed extension, caption)
        public static readonly Dictionary<string, (string Folder, string Suffix, string Ext, string Caption)> Types = new()
        {
            [DSE_PRICE] = ("DSE_PRICE", "-DSE-MARKET-PRICE.xml", ".xml", "DSE Market Price (XML)"),
            [CSE_PRICE] = ("CSE_PRICE", "-CSE-MARKET-PRICE.txt", ".txt", "CSE Market Price (TXT)"),
            [DSE_TRADE] = ("TRADE_CUST_DSE", "-DSE-ISTBROKER.txt", ".txt", "DSE Trade File (TXT)"),
            [DSE_TRADE_XML] = ("TRADE_CUST_DSE", "-DSE-ISTBROKERXML.xml", ".xml", "DSE Trade File (XML)"),
            [CSE_TRADE] = ("TRADE_CUST_CSE", "-CSE-ISTBROKER.txt", ".txt", "CSE Trade File (TXT)"),
        };

        private readonly IConfiguration _config;

        public TradeFileStore(IConfiguration config)
        {
            _config = config;
        }

        public string Root =>
            (_config["FileLocations:TradeFile"] ?? throw new Exception("FileLocations:TradeFile is missing in appsettings.json"))
            .TrimEnd('\\', '/');

        /// <summary>15-Dec-2026 -> "15-DEC-2026" (the old date text, upper case)</summary>
        public static string DatePart(DateTime date) =>
            date.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture).ToUpperInvariant();

        public string GetPath(string fileType, DateTime date)
        {
            if (!Types.TryGetValue(fileType, out var t))
                throw new Exception($"Unknown file type '{fileType}'");
            return Path.Combine(Root, t.Folder, DatePart(date) + t.Suffix);
        }

        public string GetFileName(string fileType, DateTime date) => Path.GetFileName(GetPath(fileType, date));

        /// <summary>
        /// Runs the action with the share connected using NetworkShare credentials.
        /// If the connection call fails (e.g. this server already has access), it still tries the action.
        /// </summary>
        public T UseShare<T>(Func<T> action)
        {
            NetworkConnection? connection = null;
            try
            {
                var user = _config["NetworkShare:Username"];
                if (!string.IsNullOrWhiteSpace(user))
                {
                    var credentials = new NetworkCredential(user, _config["NetworkShare:Password"], _config["NetworkShare:Domain"]);
                    try { connection = new NetworkConnection(Root, credentials); }
                    catch (InvalidOperationException) { connection = null; }
                }
                return action();
            }
            finally
            {
                connection?.Dispose();
            }
        }

        public async Task<T> UseShareAsync<T>(Func<Task<T>> action)
        {
            NetworkConnection? connection = null;
            try
            {
                var user = _config["NetworkShare:Username"];
                if (!string.IsNullOrWhiteSpace(user))
                {
                    var credentials = new NetworkCredential(user, _config["NetworkShare:Password"], _config["NetworkShare:Domain"]);
                    try { connection = new NetworkConnection(Root, credentials); }
                    catch (InvalidOperationException) { connection = null; }
                }
                return await action();
            }
            finally
            {
                connection?.Dispose();
            }
        }
    }
}
