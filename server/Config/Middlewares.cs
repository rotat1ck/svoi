using Svoi.API.Middlewares.Exceptions;

namespace Svoi.API.Config {
    public static partial class Config {
        public static WebApplication AppConfigureMiddlewares(this WebApplication app) {
            app.UseMiddleware<ExceptionMiddleware>();
            app.UseMiddleware<GroupMiddleware>();
            app.UseMiddleware<FriendMiddleware>();

            return app;
        }
    }
}
