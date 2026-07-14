using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Extensions;
using api.Interfaces;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/portfolio")]
    [ApiController]
    public class PortfolioController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IStockRepository _stockRepo;
        private readonly IPortfolioRepository _portfolioRepo;
        private readonly IFMPService _fmpService;
        public PortfolioController(UserManager<AppUser> userManager, IStockRepository stockRepo, 
        IPortfolioRepository portfolioRepo, IFMPService fmpService)
        {
            this._userManager = userManager;
            this._stockRepo = stockRepo;
            this._portfolioRepo = portfolioRepo;
            this._fmpService = fmpService;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetUserPortfolio()
        {
            // User here is being inherited from the ControllerBase, when u utilize an endpoint an http context is created
            // the User object allows for accessing everything associated with the with the user and claims
            var userName = User.GetUsername();
            var appUser = await _userManager.FindByNameAsync(userName);
            var userPortfolio = await _portfolioRepo.GetUserPortfolio(appUser);
            return Ok(userPortfolio);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddStockToPortfolio([FromQuery] string symbol)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var username = User.GetUsername();
            var appUser = await _userManager.FindByNameAsync(username);
            if (appUser == null) return BadRequest("user not found");

            // add a stock from FMPService if it doesn't exist in the db
            var stock = await _stockRepo.GetBySymbolAsync(symbol);

            if(stock == null)
            {
                stock = await _fmpService.FindStockBySymbolAsync(symbol);
                if(stock != null)
                {
                    await _stockRepo.CreateAsync(stock);
                }
                else
                {
                    return BadRequest("Stock does not exist!");
                }
            }

            // if (stock == null) return BadRequest("stock not found");

            // confirm that the stock doesn't already exist in the user's portfolio
            var userPortfolio = await _portfolioRepo.GetUserPortfolio(appUser);
            if (userPortfolio.Any(e => e.Symbol.ToLower() == symbol.ToLower()))
            {
                return BadRequest("Stock already exists in your portfolio!");
            }
            var portfolioModel = new Portfolio
            {
                StockId = stock.Id,
                AppUserId = appUser.Id
            };
            await _portfolioRepo.CreateAsync(portfolioModel);
            if (portfolioModel == null)
            {
                return StatusCode(500, "Not created...");
            }
            else
            {
                return Created();
            }
        }

        [HttpDelete]
        [Authorize]
        public async Task<IActionResult> DeleteStockFromPortfolio([FromQuery] string symbol)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // get user and their details
            var user = User.GetUsername();
            var appUser = await _userManager.FindByNameAsync(user);
            if (appUser == null) return BadRequest("user not found");

            // get user's portfolio
            var userPortfolio = await _portfolioRepo.GetUserPortfolio(appUser);

            // confirm the stock exists in the portfolio and delete
            var filteredStock = userPortfolio.Where(e => e.Symbol.ToLower() == symbol).ToList();
            if (filteredStock.Count() == 1)
            {
                var portfolioModel = await _portfolioRepo.DeleteStockFromPortfolioAsync(appUser, symbol);
                return Ok($"Stock successfully deleted from portfolio- {portfolioModel.Stock.Symbol}");
            }
            else
            {
                return BadRequest("Stock does not exist in your portfolio...");
            }
        }
    }
}