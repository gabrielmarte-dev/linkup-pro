using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Core.Application.ViewModels.Auth
{
    public class ResendActivationViewModel
    {
        [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
        [Display(Name = "Nombre de usuario")]
        public string Username { get; set; } = string.Empty;
    }
}
