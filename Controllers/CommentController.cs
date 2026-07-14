using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Comment;
using api.Extensions;
using api.Helpers;
using api.Interfaces;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/comment")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ICommentRepository _commentRepo;
        private readonly IStockRepository _stockRepo;
        private readonly UserManager<AppUser> _userManager;
        private readonly IFMPService _fmpService;
        public CommentController(ICommentRepository commentRepo, IStockRepository stockRepo, 
        UserManager<AppUser> userManager, IFMPService fmpService)
        {
            _commentRepo = commentRepo;
            _stockRepo = stockRepo;
            _userManager = userManager;
            _fmpService = fmpService;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll([FromQuery] CommentQueryObject queryObject)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var comments = await _commentRepo.GetAllAsync(queryObject);
            var commentDto = comments.Select(s => s.ToCommentDto());
            return Ok(commentDto);
        }

        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var comment = await this._commentRepo.GetByIdAsync(id);
            if (comment == null)
                return NotFound();
            // var commentDto = CommentMapper.ToCommentDto(comment);
            return Ok(CommentMapper.ToCommentDto(comment));
        }

        [HttpPost("{symbol:alpha}")]
        [Authorize]
        public async Task<IActionResult> CreateComment([FromRoute] string symbol, [FromBody] CreateCommentDto commentDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // if (!await this._stockRepo.StockExists(stockId))
            //     return BadRequest("Stock does not exist...");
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

            var user = User.GetUsername();
            var appUser = await _userManager.FindByNameAsync(user);

            var commentModel = CommentMapper.CreateCommentFromCommentDtoMapper(commentDto, stock.Id, appUser.Id);
            // commentModel.AppUserId = appUser.Id; // add the current user as the owner of the comment
            await this._commentRepo.CreateAsync(commentModel);
            return CreatedAtAction(nameof(GetById), new { id = commentModel.Id }, CommentMapper.ToCommentDto(commentModel));
        }

        [HttpPut]
        [Route("{id:int}")]
        [Authorize]
        public async Task<IActionResult> UpdateComment([FromRoute] int id, [FromBody] UpdateCommentDto updateCommentDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var commentModel = CommentMapper.UpdateCommentFromCommentDtoMapper(updateCommentDto);
            var updatedCommentModel = await this._commentRepo.UpdateAsync(id, commentModel);

            if (updatedCommentModel == null)
                return NotFound();
            return Ok(commentModel);
        }

        [HttpDelete("{id:int}")]
        [Authorize]
        public async Task<IActionResult> DeleteComment([FromRoute] int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
                
            var commentModel = await _commentRepo.DeleteAsync(id);
            if (commentModel == null)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}