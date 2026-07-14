using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Helpers
{
    public class QueryObject
    {
        public string? Symbol { get; set; }
        public string? CompanyName { get; set; }
        public string? Industry { get; set; }
        public long? MinMarketCap { get; set; }
        public long? MaxMarketCap { get; set; }
        public decimal? MinPurchase { get; set; }
        public decimal? MaxPurchase { get; set; }
        public string? SortBy { get; set; } = null;
        public bool IsDescending { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}