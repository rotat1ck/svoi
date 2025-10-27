using Microsoft.AspNetCore.Server.Kestrel.Core;
using Svoi.API.Config;

namespace Svoi.API {
    public class Program {
        public static void Main(string[] args) {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers();

            builder.Services.Configure<KestrelServerOptions>(options => {
                options.AllowSynchronousIO = true;
            });

            builder.AppInjectSecrets();

            builder.AppConfigureSQLServer();

            builder.AppConfigureRedis();

            // Настройка jwt (.env)
            builder.AppConfigureJWT();

            // Регистрация репозиториев (DI)
            builder.AppRegisterRepositories();

            // Регистрация сервисов (DI)
            builder.AppRegisterServices();

            // Профиля для маппера
            builder.AppConfigureProfiles();
           
            var app = builder.Build();

            // Добавление middlewares
            app.AppConfigureMiddlewares();

            // Запуск приложения
            app.AppRun();
        }
    }
}
