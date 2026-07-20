using System.ComponentModel.DataAnnotations;
using LinkUpPro.Core.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace LinkUpPro.Core.Application.ViewModels.Posts
{
    public class EditPostViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe ingresar el contenido de la publicación.")]
        [StringLength(1000, ErrorMessage = "La publicación no puede exceder los 1000 caracteres.")]
        [RegularExpression(@"^[^\s]+(\s+[^\s]+)*$", ErrorMessage = "El contenido no puede consistir únicamente de espacios.")]
        public string Content { get; set; } = string.Empty;

        public PostContentType ContentType { get; set; }

        public string? ImagePath { get; set; }

        public string? YouTubeUrl { get; set; }

        public PostPrivacy Privacy { get; set; }

        public bool AllowComments { get; set; }

        public IFormFile? NewImageFile { get; set; }
    }
}
