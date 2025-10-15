using Svoi.API.Profiles;

namespace Svoi.API.Config {
    public static partial class Config {
        public static WebApplicationBuilder AppConfigureProfiles(this WebApplicationBuilder builder) {
            builder.Services.AddAutoMapper(cfg => {
                cfg.AddProfile<UserProfile>();
                cfg.AddProfile<GroupProfile>();
                cfg.AddProfile<RelationProfile>();
                cfg.AddProfile<PinProfile>();
                cfg.AddProfile<SharedPinProfile>();
                cfg.AddProfile<FriendProfile>();
                cfg.AddProfile<GeoPosProfile>();
            });

            return builder;
        }
    }
}
