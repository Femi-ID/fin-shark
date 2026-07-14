using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;

namespace api.Interfaces
{
    public interface IFMPService // financial modelling prep
    {
        Task<Stock> FindStockBySymbolAsync(string symbol);
    }
}