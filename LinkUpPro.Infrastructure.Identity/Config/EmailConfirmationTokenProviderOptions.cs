using Microsoft.AspNetCore.Identity;

namespace LinkUpPro.Infrastructure.Identity.Config
{
    public class EmailConfirmationTokenProviderOptions : DataProtectionTokenProviderOptions
    {
        public EmailConfirmationTokenProviderOptions()
        {
            Name = "EmailConfirmationTokenProvider";
            TokenLifespan = TimeSpan.FromHours(24);
        }
    }
}
