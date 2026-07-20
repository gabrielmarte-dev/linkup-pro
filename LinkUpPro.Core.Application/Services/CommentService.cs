using AutoMapper;
using LinkUpPro.Core.Application.Common;
using LinkUpPro.Core.Application.DTOs.Posts;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Core.Domain.Enums;

namespace LinkUpPro.Core.Application.Services
{
    public class CommentService : GenericService<CommentDto, Comment, int>, ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IPostRepository _postRepository;
        private readonly IFriendshipRepository _friendshipRepository;
        private readonly INotificationService _notificationService;

        public CommentService(
            ICommentRepository commentRepository,
            IPostRepository postRepository,
            IFriendshipRepository friendshipRepository,
            INotificationService notificationService,
            IMapper mapper) : base(commentRepository, mapper)
        {
            _commentRepository = commentRepository;
            _postRepository = postRepository;
            _friendshipRepository = friendshipRepository;
            _notificationService = notificationService;
        }

        public async Task<Result<CommentDto>> AddCommentAsync(string userId, int postId, string content, int? parentCommentId = null)
        {
            var post = await _postRepository.GetByIdAsync(postId);
            if (post == null || post.IsDeleted)
            {
                return Result<CommentDto>.Failure("La publicación no se encuentra disponible.");
            }

            if (!post.AllowComments)
            {
                return Result<CommentDto>.Failure("Los comentarios están desactivados para esta publicación.");
            }

            if (string.IsNullOrEmpty(content) || string.IsNullOrWhiteSpace(content))
            {
                return Result<CommentDto>.Failure("Debe ingresar el contenido del comentario.");
            }

            if (content.Length > 500)
            {
                return Result<CommentDto>.Failure("El comentario no puede exceder los 500 caracteres.");
            }

            // Validar acceso segun privacidad
            if (post.UserId != userId)
            {
                if (post.Privacy == PostPrivacy.OnlyMe)
                {
                    return Result<CommentDto>.Failure("No posee permisos para realizar esta acción.");
                }

                if (post.Privacy == PostPrivacy.FriendsOnly)
                {
                    var areFriends = await _friendshipRepository.AreFriendsAsync(userId, post.UserId);
                    if (!areFriends)
                    {
                        return Result<CommentDto>.Failure("No posee permisos para realizar esta acción.");
                    }
                }
            }

            Comment? parent = null;
            if (parentCommentId.HasValue)
            {
                parent = await _commentRepository.GetByIdAsync(parentCommentId.Value);
                if (parent == null || parent.IsDeleted)
                {
                    return Result<CommentDto>.Failure("El comentario al que intenta responder ya no está disponible.");
                }
            }

            var newComment = new Comment
            {
                PostId = postId,
                SenderId = userId,
                Content = content.Trim(),
                ParentCommentId = parentCommentId,
                CreatedAt = DateTime.UtcNow
            };

            var savedComment = await _commentRepository.AddAsync(newComment);

            // Cargar datos de navegacion para el DTO
            var loadedComment = await _commentRepository.GetByIdAsync(savedComment.Id);
            var commentDto = _mapper.Map<CommentDto>(loadedComment);
            commentDto.IsFriendWithCurrentUser = true;

            // Disparar Notificaciones
            if (parentCommentId.HasValue && parent != null)
            {
                if (parent.SenderId != userId)
                {
                    await _notificationService.CreateNotificationAsync(parent.SenderId, userId, NotificationActivityType.Reply, postId);
                }
            }
            else
            {
                if (post.UserId != userId)
                {
                    await _notificationService.CreateNotificationAsync(post.UserId, userId, NotificationActivityType.Comment, postId);
                }
            }

            return Result<CommentDto>.Success(commentDto);
        }

        public async Task<Result> UpdateCommentAsync(int commentId, string userId, string content)
        {
            var comment = await _commentRepository.GetByIdAsync(commentId);
            if (comment == null || comment.IsDeleted)
            {
                return Result.Failure("El comentario no está disponible.");
            }

            if (comment.SenderId != userId)
            {
                return Result.Failure("No posee permisos para editar este contenido.");
            }

            if (string.IsNullOrEmpty(content) || string.IsNullOrWhiteSpace(content))
            {
                return Result.Failure("Debe ingresar el contenido del comentario.");
            }

            if (content.Length > 500)
            {
                return Result.Failure("El comentario no puede exceder los 500 caracteres.");
            }

            comment.Content = content.Trim();
            comment.IsEdited = true;
            comment.UpdatedAt = DateTime.UtcNow;

            await _commentRepository.UpdateAsync(comment, comment.Id);
            return Result.Success();
        }

        public async Task<Result> DeleteCommentAsync(int commentId, string userId)
        {
            var comment = await _commentRepository.GetByIdAsync(commentId);
            if (comment == null || comment.IsDeleted)
            {
                return Result.Failure("El comentario no está disponible.");
            }

            if (comment.SenderId != userId)
            {
                return Result.Failure("No posee permisos para realizar esta acción.");
            }

            var repliesCount = await _commentRepository.GetRepliesCountAsync(commentId);
            if (repliesCount > 0)
            {
                // Borrado logico si tiene respuestas
                comment.IsDeleted = true;
                comment.Content = "Este comentario fue eliminado.";
                await _commentRepository.UpdateAsync(comment, comment.Id);
            }
            else
            {
                // Borrado fisico si no tiene respuestas
                await _commentRepository.DeleteAsync(comment);
            }

            return Result.Success();
        }

        public async Task<Result<List<CommentDto>>> GetCommentsForPostAsync(int postId, string userId)
        {
            var post = await _postRepository.GetByIdAsync(postId);
            if (post == null || post.IsDeleted)
            {
                return Result<List<CommentDto>>.Failure("La publicación no está disponible.");
            }

            // Validar acceso por privacidad
            if (post.UserId != userId)
            {
                if (post.Privacy == PostPrivacy.OnlyMe)
                {
                    return Result<List<CommentDto>>.Failure("No posee permisos para visualizar esta publicación.");
                }

                if (post.Privacy == PostPrivacy.FriendsOnly)
                {
                    var areFriends = await _friendshipRepository.AreFriendsAsync(userId, post.UserId);
                    if (!areFriends)
                    {
                        return Result<List<CommentDto>>.Failure("No posee permisos para visualizar esta publicación.");
                    }
                }
            }

            var comments = await _commentRepository.GetCommentsForPostAsync(postId);
            var allDtos = new List<CommentDto>();

            foreach (var c in comments)
            {
                var dto = _mapper.Map<CommentDto>(c);
                dto.IsFriendWithCurrentUser = (c.SenderId == userId) || await _friendshipRepository.AreFriendsAsync(userId, c.SenderId);
                allDtos.Add(dto);
            }

            // Construir el arbol jerarquico
            var lookup = allDtos.ToLookup(d => d.ParentCommentId);
            var topLevel = lookup[null].OrderBy(c => c.CreatedAt).ToList();

            foreach (var top in topLevel)
            {
                top.Replies = BuildRepliesTree(top.Id, lookup);
            }

            return Result<List<CommentDto>>.Success(topLevel);
        }

        private List<CommentDto> BuildRepliesTree(int parentId, ILookup<int?, CommentDto> lookup)
        {
            var list = lookup[parentId].OrderBy(r => r.CreatedAt).ToList();
            foreach (var reply in list)
            {
                reply.Replies = BuildRepliesTree(reply.Id, lookup);
            }
            return list;
        }
    }
}
