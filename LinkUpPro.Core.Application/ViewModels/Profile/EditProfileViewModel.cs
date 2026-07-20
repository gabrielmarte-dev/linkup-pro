using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace LinkUpPro.Core.Application.ViewModels.Profile
{
    public class EditProfileViewModel
    {
        [Required(ErrorMessage = "Debe ingresar su nombre.")]
        [RegularExpression(@"^[^\s]+(\s+[^\s]+)*$", ErrorMessage = "El nombre no puede consistir únicamente de espacios.")]
        [Display(Name = "Nombre")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar su apellido.")]
        [RegularExpression(@"^[^\s]+(\s+[^\s]+)*$", ErrorMessage = "El apellido no puede consistir únicamente de espacios.")]
        [Display(Name = "Apellido")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar un número telefónico válido de República Dominicana.")]
        [RegularExpression(@"^(809|829|849)-\d{3}-\d{4}$", ErrorMessage = "Debe ingresar un número telefónico válido de República Dominicana (ej. 809-555-1234).")]
        [Display(Name = "Teléfono")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Display(Name = "Nueva foto de perfil")]
        public IFormFile? ProfilePicture { get; set; }

        public string? ProfilePicturePath { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Contraseña actual")]
        public string? CurrentPassword { get; set; }

        [DataType(DataType.Password)]
        [RegularExpression(@"^(?:|(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,})$", 
            ErrorMessage = "La nueva contraseña debe tener al menos 8 caracteres, una letra mayúscula, una letra minúscula, un número y un carácter especial.")]
        [Display(Name = "Nueva contraseña")]
        public string? NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "La nueva contraseña y su confirmación no coinciden.")]
        [Display(Name = "Confirmar nueva contraseña")]
        public string? ConfirmPassword { get; set; }
    }
}
