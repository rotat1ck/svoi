using Svoi.API.Repositories.Auth;
using Svoi.API.Repositories.Auth.Verify;
using Svoi.API.Repositories.Friends;
using Svoi.API.Repositories.Groups;
using Svoi.API.Repositories.Groups.GroupRepository;
using Svoi.API.Repositories.Pins;
using Svoi.API.Repositories.Pins.PinRepository;

namespace Svoi.API.Config {
    public static partial class Config {
        public static WebApplicationBuilder AppRegisterRepositories(this WebApplicationBuilder builder) {
            builder.Services.AddScoped<IVerifyRepository, VerifyRepository>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IGroupRepository, GroupRepository>();
            builder.Services.AddScoped<IPinRepository, PinRepository>();
            builder.Services.AddScoped<IFriendRepository, FriendRepository>();

            return builder;
        }
    }
}
