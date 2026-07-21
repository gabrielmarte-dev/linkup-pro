using Microsoft.AspNetCore.Identity;

namespace LinkUpPro.Infrastructure.Identity.Config
{
    public class PasswordResetTokenProviderOptions : DataProtectionTokenProviderOptions
    {
        public PasswordResetTokenProviderOptions()
        {
            Name = "PasswordResetTokenProvider";
            TokenLifespan = TimeSpan.FromHours(1);
        }
    }
}
