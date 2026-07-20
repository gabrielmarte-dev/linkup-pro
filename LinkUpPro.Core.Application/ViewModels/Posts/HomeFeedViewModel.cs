using System.ComponentModel.DataAnnotations;
using LinkUpPro.Core.Application.DTOs.Posts;
using LinkUpPro.Core.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace LinkUpPro.Core.Application.ViewModels.Posts
{
    public class HomeFeedViewModel
    {
        // Filtros de Busqueda
        public string? SearchContent { get; set; }
        public string? ContentType { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string? EditState { get; set; }
        
        // Listado de Posts para Renderizar
        public List<PostDto> Posts { get; set; } = new List<PostDto>();

        // Formulario de Creacion de Nueva Publicacion
        [Required(ErrorMessage = "Debe ingresar el contenido de la publicación.")]
        [StringLength(1000, ErrorMessage = "La publicación no puede exceder los 1000 caracteres.")]
        [RegularExpression(@"^[^\s]+(\s+[^\s]+)*$", ErrorMessage = "El contenido no puede consistir únicamente de espacios.")]
        public string NewPostContent { get; set; } = string.Empty;

        public PostContentType NewPostContentType { get; set; } = PostContentType.Image;

        public IFormFile? NewPostImageFile { get; set; }

        public string? NewPostYouTubeUrl { get; set; }

        public PostPrivacy NewPostPrivacy { get; set; } = PostPrivacy.FriendsOnly;

        public bool NewPostAllowComments { get; set; } = true;
    }
}
