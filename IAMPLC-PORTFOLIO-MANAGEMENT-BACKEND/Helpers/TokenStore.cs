using System.Collections.Concurrent;

namespace PortfolioManagement.Helpers
{
    public static class TokenStore
    {
        // Thread-safe dictionary for storing blacklisted (logged-out) tokens
        public static ConcurrentDictionary<string, bool> BlacklistedTokens
            = new ConcurrentDictionary<string, bool>();
    }
}
