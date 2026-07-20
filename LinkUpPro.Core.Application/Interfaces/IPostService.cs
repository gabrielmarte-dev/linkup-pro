using LinkUpPro.Core.Application.Common;
using LinkUpPro.Core.Application.DTOs.Posts;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace LinkUpPro.Core.Application.Interfaces
{
    public interface IPostService : IGenericService<PostDto, Post, int>
    {
        Task<Result<PostDto>> CreatePostAsync(string userId, string content, PostContentType contentType, PostPrivacy privacy, bool allowComments, IFormFile? imageFile, string? youtubeUrl);
        Task<Result> UpdatePostAsync(int postId, string userId, string content, PostContentType contentType, PostPrivacy privacy, bool allowComments, IFormFile? imageFile, string? youtubeUrl);
        Task<Result> DeletePostAsync(int postId, string userId);
        Task<Result<List<PostDto>>> GetHomeFeedAsync(string userId, string? searchContent = null, string? contentType = null, DateTime? dateFrom = null, DateTime? dateTo = null, string? editState = null);
        Task<Result<List<PostDto>>> GetFriendsFeedAsync(string userId, string? searchContent = null, string? friendId = null, string? contentType = null, DateTime? dateFrom = null, DateTime? dateTo = null, string? editState = null);
        Task<Result<PostDto>> GetPostDetailsAsync(int postId, string userId);
    }
}
