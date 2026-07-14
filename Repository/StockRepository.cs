using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.Stock;
using api.Helpers;
using api.Interfaces;
using api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class StockRepository : IStockRepository
    {
        private readonly ApplicationDBContext _context;
        public StockRepository(ApplicationDBContext context)
        { _context = context; }

        public async Task<Stock> CreateAsync(Stock stockModel)
        {
            await _context.Stocks.AddAsync(stockModel);
            await _context.SaveChangesAsync();
            return stockModel;
        }

        public async Task<Stock?> DeleteAsync(int id)
        {
            var stockModel = await this._context.Stocks.FirstOrDefaultAsync(x => x.Id == id);
            if (stockModel == null)
            {
                return null;
            }
            _context.Stocks.Remove(stockModel);
            await _context.SaveChangesAsync();
            return stockModel;
        }

        public async Task<List<Stock>> GetAllAsync(QueryObject query)
        {
            var stock = _context.Stocks.Include(c => c.Comments).ThenInclude(a => a.AppUser).AsQueryable();
            if (!string.IsNullOrWhiteSpace(query.Symbol))
            {
                stock = stock.Where(s => s.Symbol == query.Symbol);
            }
            if (!string.IsNullOrWhiteSpace(query.CompanyName))
            {
                stock = stock.Where(s => s.CompanyName == query.CompanyName);
            }
            if (!string.IsNullOrWhiteSpace(query.Industry))
            {
                stock = stock.Where(s => s.Industry == query.Industry);
            }
            if (query.MinMarketCap.HasValue)
            {
                stock = stock.Where(s => s.MarketCap >= query.MinMarketCap);
            }
            if (query.MaxMarketCap.HasValue)
            {
                stock = stock.Where(s => s.MarketCap <= query.MaxMarketCap);
            }
            if (query.MinPurchase.HasValue)
            {
                stock = stock.Where(s => s.Purchase >= query.MinPurchase);
            }
            if (query.MaxPurchase.HasValue)
            {
                stock = stock.Where(s => s.Purchase <= query.MaxPurchase);
            }

            // sorting
            if (!string.IsNullOrWhiteSpace(query.SortBy))
            {
                if (query.SortBy.Equals("Symbol", StringComparison.OrdinalIgnoreCase))
                {
                    stock = query.IsDescending ? stock.OrderByDescending(s => s.Symbol) : stock.OrderBy(s => s.Symbol);
                }
                if (query.SortBy.Equals("CompanyName"))
                {
                    stock = query.IsDescending ? stock.OrderByDescending(s => s.CompanyName) : stock.OrderBy(s => s.CompanyName);
                }
                if (query.SortBy.Equals("Industry"))
                {
                    stock = query.IsDescending ? stock.OrderByDescending(s => s.Industry) : stock.OrderBy(s => s.Industry);
                }
                if (query.SortBy.Equals("MarketCap"))
                {
                    stock = query.IsDescending ? stock.OrderByDescending(s => s.MarketCap) : stock.OrderBy(s => s.MarketCap);
                }
            }

            var skipNumber = (query.PageNumber - 1) * query.PageSize;

            return await stock.Skip(skipNumber).Take(query.PageSize).ToListAsync();
        }

        public async Task<Stock?> GetByIdAsync(int id)
        {
            var stockModel = await this._context.Stocks.Include(c => c.Comments).ThenInclude(a => a.AppUser).FirstOrDefaultAsync(i => i.Id == id);
            if (stockModel == null)
            {
                return null;
            }
            return stockModel;
        }

        public async Task<Stock?> GetBySymbolAsync(string symbol)
        {
            var stock = await this._context.Stocks.FirstOrDefaultAsync(x => x.Symbol == symbol);
            if(stock == null) return null;

            return stock;
        }

        public Task<bool> StockExists(int id)
        {
            return this._context.Stocks.AnyAsync(s => s.Id == id);
        }

        public async Task<Stock?> UpdateAsync(int id, UpdateStockRequestDto stockDto)
        {
            var existingStock = await this._context.Stocks.FirstOrDefaultAsync(x => x.Id == id);
            if (existingStock == null)
            {
                return null;
            }
            existingStock.Symbol = stockDto.Symbol;
            existingStock.CompanyName = stockDto.CompanyName;
            existingStock.Purchase = stockDto.Purchase;
            existingStock.LastDiv = stockDto.LastDiv;
            existingStock.Industry = stockDto.Industry;
            existingStock.MarketCap = stockDto.MarketCap;

            await _context.SaveChangesAsync();
            return existingStock;

        }
    }
}