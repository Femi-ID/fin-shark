using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Comment;
using api.Models;

namespace api.Mappers
{
    public static class CommentMapper
    {
        // maps a dto to a model instance
        public static CommentDto ToCommentDto(this Comment commentModel)
        // takes a Comment model object and returns the equivalent Dto
        {
            return new CommentDto
            {
                Id = commentModel.Id,
                Title = commentModel.Title,
                Content = commentModel.Content,
                CreatedOn = commentModel.CreatedOn,
                CreatedBy = commentModel.AppUser.UserName,
                StockId = commentModel.StockId,
            };
        }

        public static Comment CreateCommentFromCommentDtoMapper(this CreateCommentDto commentDto, int stockId, string appUserId)
        // takes a commentDto and returns the equivalent Comment object
        {
            return new Comment
            {
                Title = commentDto.Title,
                Content = commentDto.Content,
                StockId = stockId,
                AppUserId = appUserId
                // StockId = commentDto.StockId
            };
        }

        public static Comment UpdateCommentFromCommentDtoMapper(this UpdateCommentDto commentDto)
        // takes a commentDto and returns the equivalent Comment object
        {
            return new Comment
            {
                Title = commentDto.Title,
                Content = commentDto.Content,
            };
        }
    }
}