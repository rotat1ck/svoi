using DotNetEnv;
using StackExchange.Redis;
using Svoi.API.Data;

namespace Svoi.API.Config {
    public static partial class Config {
        public static WebApplicationBuilder AppConfigureRedis(this WebApplicationBuilder builder) {
            string? connectionString;

            if (builder.Environment.IsDevelopment()) {
                Env.Load();
                var password = Environment.GetEnvironmentVariable("REDIS_PASSWORD");
                if (string.IsNullOrWhiteSpace(password)) {
                    Console.WriteLine("Пароль Redis не указан");
                    Environment.Exit(-1);
                }
                var serverOption = builder.Configuration.GetConnectionString("DevRedisConnection");
                connectionString = serverOption?.Replace("{REDIS_PASSWORD}", password);
            } else {
                connectionString = builder.Configuration["RedisConnection"];
            }

            // redis wrapper
            builder.Services.AddStackExchangeRedisCache(options => {
                options.Configuration = connectionString;
                options.InstanceName = "SvoiCache:";
            });
            builder.Services.AddSingleton<ApplicationCacheContext>();

            // base redis
            builder.Services.AddSingleton<IConnectionMultiplexer>(p => 
                ConnectionMultiplexer.Connect(connectionString!)
            );
            
            return builder;
        }
    }
}
