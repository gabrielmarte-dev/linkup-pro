using Microsoft.AspNetCore.Identity;

namespace LinkUpPro.Infrastructure.Identity.Entities
{
    public class ApplicationUser : IdentityUser
    {
        // Hereda de IdentityUser para manejar la autenticacion y las credenciales.
        // Se asocia 1-a-1 con la entidad User del dominio compartiendo el mismo Id.
    }
}
