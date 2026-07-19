using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Application.Mappings;
using LinkUpPro.Core.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace LinkUpPro.Core.Application.Config
{
    public static class ServiceRegistration
    {
        public static void AddApplicationLayer(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg => { },
                typeof(UserProfile),
                typeof(PostsProfile),
                typeof(FriendsProfile),
                typeof(NotificationsProfile),
                typeof(BattleshipProfile)
            );

            services.AddScoped(typeof(IGenericService<,,>), typeof(GenericService<,,>));
            services.AddScoped<IFriendService, FriendService>();
            services.AddScoped<IFriendRequestService, FriendRequestService>();
            services.AddScoped<IPostService, PostService>();
            services.AddScoped<ICommentService, CommentService>();
            services.AddScoped<IPostReactionService, PostReactionService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IBattleshipService, BattleshipService>();
        }
    }
}
