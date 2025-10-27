using System.Text.Json;
using StackExchange.Redis;
using Svoi.API.DTO.Requests.Auth;
using Svoi.API.Enums;
using Svoi.API.Models;
using Svoi.API.Repositories.Auth.Verify;

namespace Svoi.API.Services.Auth.Verify {
    public class VerifyService : IVerifyService {
        private readonly IConnectionMultiplexer redis;
        private readonly IVerifyRepository repository;
        private readonly HttpClient client;
        private readonly IConfiguration configuration;

        public VerifyService(IConnectionMultiplexer redis, IVerifyRepository repository, HttpClient client, IConfiguration configuration) {
            this.redis = redis;
            this.repository = repository;
            this.client = client;
            this.configuration = configuration;
        }

        public async Task SubscribeAsync(PhoneVerificationRequest request, StreamWriter writer, CancellationToken cancellationToken) {
            // Получение check_id от sms.ru
            var response = await client.GetAsync($"https://sms.ru/callcheck/add?api_id={configuration["SMSRU_APIKEY"]}&phone={request.phone}&json=1");
            var jsonStr = await response.Content.ReadAsStringAsync();
            using var json = JsonDocument.Parse(jsonStr);
            if (!json.RootElement.TryGetProperty("check_id", out var id)) {
                throw new Exception("SMS.RU Exception");
            }
            string check_id = id.ToString();
            await writer.WriteAsync("data: Request made\n\n"); 
            await writer.FlushAsync();

            // Обновление данных в таблице верификаций
            var pendingVerification = await repository.GetVerificationByPhoneAsync(request.phone);
            if (pendingVerification != null) {
                pendingVerification.check_id = check_id;
                await repository.UpdateVerificationAsync(pendingVerification);
            } else {
                await repository.CreateVerificationAsync(new PhoneVerification {
                    check_id = check_id,
                    phone = request.phone,
                });
            }

            // Прослушивание канала на результат от webhook'a
            var subscriber = redis.GetSubscriber();
            subscriber.Subscribe($"verification:{check_id}", async (channel, message) => {
                if (cancellationToken.IsCancellationRequested) return;
                int result = JsonSerializer.Deserialize<int>(message!);
                await SendResultAsync(result, writer);
                await subscriber.UnsubscribeAllAsync();
            });
        }

        public async Task PublishAsync(string check_id) {
            // Обновление верификаций
            var verification = await repository.GetVerificationByCheckIdAsync(check_id)!;

            if (verification!.updated_at + TimeSpan.FromMinutes(5) > DateTime.UtcNow) {
                verification.status = (int)VerificationEnum.Success;
                verification = await repository.UpdateVerificationAsync(verification);
            } else {
                verification.status = (int)VerificationEnum.Failed;
                verification = await repository.UpdateVerificationAsync(verification);
            }

            // Возврат к subscriber'y
            var subscriber = redis.GetSubscriber();
            await subscriber.PublishAsync($"verification:{check_id}", verification.status);
        }

        public async Task SendResultAsync(int result, StreamWriter writer) {
            await writer.WriteLineAsync($"data: {result}");
            await writer.WriteLineAsync();
            await writer.FlushAsync();
            writer.Close();
        }
    }
}
