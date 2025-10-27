using Svoi.API.Services.JWT;
using Svoi.API.Services.Groups;
using Svoi.API.Services.Groups.GroupService;
using Svoi.API.Services.Pins.PinService;
using Svoi.API.Services.Pins;
using Svoi.API.Services.Friends;
using Svoi.API.Services.Auth;
using Svoi.API.Services.Friends.SSE;
using Svoi.API.Services.Auth.Verify;

namespace Svoi.API.Config {
    public static partial class Config {
        public static WebApplicationBuilder AppRegisterServices(this WebApplicationBuilder builder) {
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IGroupService, GroupService>();
            builder.Services.AddScoped<IPinService, PinService>();
            builder.Services.AddScoped<IFriendService, FriendService>();

            builder.Services.AddHttpClient();
            builder.Services.AddScoped<IFriendSseService, FriendSseService>();
            builder.Services.AddScoped<IVerifyService, VerifyService>();

            return builder;
        }
    }
}
