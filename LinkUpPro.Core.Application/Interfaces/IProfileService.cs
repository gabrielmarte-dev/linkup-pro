using LinkUpPro.Core.Application.Common;
using LinkUpPro.Core.Application.ViewModels.Profile;

namespace LinkUpPro.Core.Application.Interfaces
{
    public interface IProfileService
    {
        Task<Result<ProfileViewModel>> GetProfileAsync(string userId);
        Task<Result> UpdateProfileAsync(EditProfileViewModel model, string userId);
    }
}
