using Svoi.API.Repositories;
using Svoi.API.Repositories.Groups;
using Svoi.API.Repositories.Groups.GroupRepository;

namespace Svoi.API.Config {
    public static partial class Config {
        public static WebApplicationBuilder AppRegisterRepositories(this WebApplicationBuilder builder) {
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IGroupRepository, GroupRepository>();

            return builder;
        }
    }
}
