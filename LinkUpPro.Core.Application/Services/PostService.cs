using System.Text.RegularExpressions;
using AutoMapper;
using LinkUpPro.Core.Application.Common;
using LinkUpPro.Core.Application.DTOs.Posts;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Core.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace LinkUpPro.Core.Application.Services
{
    public class PostService : GenericService<PostDto, Post, int>, IPostService
    {
        private readonly IPostRepository _postRepository;
        private readonly IFriendshipRepository _friendshipRepository;
        private readonly IUserRepository _userRepository;
        private readonly IFileStorageService _fileStorageService;
        private readonly IPostReactionRepository _postReactionRepository;
        private readonly ICommentService _commentService;

        public PostService(
            IPostRepository postRepository,
            IFriendshipRepository friendshipRepository,
            IUserRepository userRepository,
            IFileStorageService fileStorageService,
            IPostReactionRepository postReactionRepository,
            ICommentService commentService,
            IMapper mapper) : base(postRepository, mapper)
        {
            _postRepository = postRepository;
            _friendshipRepository = friendshipRepository;
            _userRepository = userRepository;
            _fileStorageService = fileStorageService;
            _postReactionRepository = postReactionRepository;
            _commentService = commentService;
        }

        public async Task<Result<PostDto>> CreatePostAsync(
            string userId, 
            string content, 
            PostContentType contentType, 
            PostPrivacy privacy, 
            bool allowComments, 
            IFormFile? imageFile, 
            string? youtubeUrl)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || !user.IsActive)
            {
                return Result<PostDto>.Failure("El usuario no existe o está inactivo.");
            }

            if (string.IsNullOrEmpty(content) || string.IsNullOrWhiteSpace(content))
            {
                return Result<PostDto>.Failure("Debe ingresar el contenido de la publicación.");
            }

            if (content.Length > 1000)
            {
                return Result<PostDto>.Failure("La publicación no puede exceder los 1000 caracteres.");
            }

            string? imagePath = null;
            string? videoId = null;

            if (contentType == PostContentType.Image)
            {
                if (imageFile == null)
                {
                    return Result<PostDto>.Failure("Debe seleccionar una imagen para crear la publicación.");
                }

                var ext = Path.GetExtension(imageFile.FileName).ToLower();
                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".webp")
                {
                    return Result<PostDto>.Failure("El archivo seleccionado no tiene un formato de imagen válido.");
                }

                if (imageFile.Length > 5 * 1024 * 1024)
                {
                    return Result<PostDto>.Failure("La imagen seleccionada no puede superar los 5 MB.");
                }

                try
                {
                    using (var stream = imageFile.OpenReadStream())
                    {
                        imagePath = await _fileStorageService.SaveFileAsync(stream, imageFile.FileName, "posts");
                    }
                }
                catch
                {
                    return Result<PostDto>.Failure("No fue posible guardar la imagen de la publicación.");
                }
            }
            else if (contentType == PostContentType.Video)
            {
                if (string.IsNullOrEmpty(youtubeUrl))
                {
                    return Result<PostDto>.Failure("Debe ingresar un enlace válido de YouTube.");
                }

                videoId = ExtractYouTubeVideoId(youtubeUrl);
                if (string.IsNullOrEmpty(videoId))
                {
                    return Result<PostDto>.Failure("Debe ingresar un enlace válido de YouTube.");
                }
            }

            var post = new Post
            {
                UserId = userId,
                Content = content.Trim(),
                ContentType = contentType,
                ImagePath = imagePath,
                YouTubeVideoId = videoId,
                Privacy = privacy,
                AllowComments = allowComments,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow
            };

            var savedPost = await _postRepository.AddAsync(post);
            var postDto = _mapper.Map<PostDto>(savedPost);
            return Result<PostDto>.Success(postDto);
        }

        public async Task<Result> UpdatePostAsync(
            int postId, 
            string userId, 
            string content, 
            PostContentType contentType, 
            PostPrivacy privacy, 
            bool allowComments, 
            IFormFile? imageFile, 
            string? youtubeUrl)
        {
            var post = await _postRepository.GetByIdAsync(postId);
            if (post == null || post.IsDeleted)
            {
                return Result.Failure("La publicación no se encuentra disponible.");
            }

            if (post.UserId != userId)
            {
                return Result.Failure("No posee permisos para editar esta publicación.");
            }

            if (string.IsNullOrEmpty(content) || string.IsNullOrWhiteSpace(content))
            {
                return Result.Failure("Debe ingresar el contenido de la publicación.");
            }

            if (content.Length > 1000)
            {
                return Result.Failure("La publicación no puede exceder los 1000 caracteres.");
            }

            string? newImagePath = post.ImagePath;
            string? newVideoId = post.YouTubeVideoId;
            bool deleteOldImage = false;

            if (contentType == PostContentType.Image)
            {
                // Limpiar enlace de video
                newVideoId = null;

                if (imageFile != null)
                {
                    var ext = Path.GetExtension(imageFile.FileName).ToLower();
                    if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".webp")
                    {
                        return Result.Failure("El archivo seleccionado no tiene un formato de imagen válido.");
                    }

                    if (imageFile.Length > 5 * 1024 * 1024)
                    {
                        return Result.Failure("La imagen seleccionada no puede superar los 5 MB.");
                    }

                    try
                    {
                        using (var stream = imageFile.OpenReadStream())
                        {
                            newImagePath = await _fileStorageService.SaveFileAsync(stream, imageFile.FileName, "posts");
                            deleteOldImage = true;
                        }
                    }
                    catch
                    {
                        return Result.Failure("No fue posible guardar la nueva imagen.");
                    }
                }
                else if (string.IsNullOrEmpty(newImagePath))
                {
                    return Result.Failure("Debe seleccionar una imagen para la publicación.");
                }
            }
            else if (contentType == PostContentType.Video)
            {
                if (string.IsNullOrEmpty(youtubeUrl))
                {
                    return Result.Failure("Debe ingresar un enlace válido de YouTube.");
                }

                newVideoId = ExtractYouTubeVideoId(youtubeUrl);
                if (string.IsNullOrEmpty(newVideoId))
                {
                    return Result.Failure("Debe ingresar un enlace válido de YouTube.");
                }

                // Limpiar imagen y marcar para borrado del servidor
                if (!string.IsNullOrEmpty(post.ImagePath))
                {
                    deleteOldImage = true;
                }
                newImagePath = null;
            }

            var oldImagePath = post.ImagePath;

            post.Content = content.Trim();
            post.ContentType = contentType;
            post.ImagePath = newImagePath;
            post.YouTubeVideoId = newVideoId;
            post.Privacy = privacy;
            post.AllowComments = allowComments;
            post.UpdatedAt = DateTime.UtcNow;

            await _postRepository.UpdateAsync(post, post.Id);

            // Eliminar fisicamente imagen vieja del servidor si se reemplazo o cambio a video
            if (deleteOldImage && !string.IsNullOrEmpty(oldImagePath))
            {
                _fileStorageService.DeleteFile(oldImagePath);
            }

            return Result.Success();
        }

        public async Task<Result> DeletePostAsync(int postId, string userId)
        {
            var post = await _postRepository.GetByIdAsync(postId);
            if (post == null || post.IsDeleted)
            {
                return Result.Failure("La publicación no está disponible.");
            }

            if (post.UserId != userId)
            {
                return Result.Failure("No posee permisos para realizar esta acción.");
            }

            post.IsDeleted = true;
            await _postRepository.UpdateAsync(post, post.Id);
            return Result.Success();
        }

        public async Task<Result<List<PostDto>>> GetHomeFeedAsync(
            string userId, 
            string? searchContent = null, 
            string? contentType = null, 
            DateTime? dateFrom = null, 
            DateTime? dateTo = null, 
            string? editState = null)
        {
            var posts = await _postRepository.GetFeedQueryAsync(userId, searchContent, contentType, dateFrom, dateTo, editState);
            var dtos = new List<PostDto>();

            foreach (var p in posts)
            {
                var dto = await MapPostToDtoAsync(p, userId);
                dtos.Add(dto);
            }

            return Result<List<PostDto>>.Success(dtos);
        }

        public async Task<Result<List<PostDto>>> GetFriendsFeedAsync(
            string userId, 
            string? searchContent = null, 
            string? friendId = null, 
            string? contentType = null, 
            DateTime? dateFrom = null, 
            DateTime? dateTo = null, 
            string? editState = null)
        {
            var friendships = await _friendshipRepository.GetFriendsListAsync(userId);
            var friendIds = friendships.Select(f => f.UserId1 == userId ? f.UserId2 : f.UserId1).ToList();

            var posts = await _postRepository.GetFriendsFeedQueryAsync(userId, friendIds, searchContent, friendId, contentType, dateFrom, dateTo, editState);
            var dtos = new List<PostDto>();

            foreach (var p in posts)
            {
                var dto = await MapPostToDtoAsync(p, userId);
                dtos.Add(dto);
            }

            return Result<List<PostDto>>.Success(dtos);
        }

        public async Task<Result<PostDto>> GetPostDetailsAsync(int postId, string userId)
        {
            var post = await _postRepository.GetPostDetailsAsync(postId);
            if (post == null)
            {
                return Result<PostDto>.Failure("La publicación no se encuentra disponible.");
            }

            // Validar acceso segun privacidad
            if (post.UserId != userId)
            {
                if (post.Privacy == PostPrivacy.OnlyMe)
                {
                    return Result<PostDto>.Failure("No posee permisos para visualizar esta publicación.");
                }

                if (post.Privacy == PostPrivacy.FriendsOnly)
                {
                    var areFriends = await _friendshipRepository.AreFriendsAsync(userId, post.UserId);
                    if (!areFriends)
                    {
                        return Result<PostDto>.Failure("No posee permisos para visualizar esta publicación.");
                    }
                }
            }

            var dto = await MapPostToDtoAsync(post, userId);

            // Cargar comentarios
            var commentsResult = await _commentService.GetCommentsForPostAsync(postId, userId);
            if (commentsResult.IsSuccess)
            {
                dto.Comments = commentsResult.Value;
            }

            return Result<PostDto>.Success(dto);
        }

        private async Task<PostDto> MapPostToDtoAsync(Post p, string currentUserId)
        {
            var dto = _mapper.Map<PostDto>(p);
            dto.LikesCount = await _postReactionRepository.GetLikesCountAsync(p.Id);
            dto.DislikesCount = await _postReactionRepository.GetDislikesCountAsync(p.Id);

            var activeReaction = await _postReactionRepository.GetByKeysAsync(p.Id, currentUserId);
            if (activeReaction != null)
            {
                dto.CurrentUserReaction = activeReaction.ReactionType;
            }

            return dto;
        }

        private string? ExtractYouTubeVideoId(string url)
        {
            if (string.IsNullOrEmpty(url)) return null;

            var pattern = @"(?:https?:\/\/)?(?:www\.)?(?:youtube\.com\/(?:[^\/\n\s]+\/\S+\/|(?:v|e(?:mbed)?)\/|\S*?[?&]v=)|youtu\.be\/)([a-zA-Z0-9_-]{11})";
            var match = Regex.Match(url, pattern);

            return match.Success ? match.Groups[1].Value : null;
        }
    }
}
