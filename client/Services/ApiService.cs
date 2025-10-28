using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using rodnie.Services;

namespace svoi.Services {
    class ApiService : IApiService {
        private readonly HttpClient client;
        private readonly string BaseUri;

        public ApiService(HttpClient client) {
            this.client = client;
            this.BaseUri = "https://svoi.rotatick.ru/";
        }

        public async Task<TResponse> HttpAsync<TRequest, TResponse>(HttpMethod method, string uri, TRequest? request, string? token = null) {
            string endPoint = $"{BaseUri.TrimEnd('/')}/{uri.TrimStart('/')}";

            var requestMessage = new HttpRequestMessage {
                RequestUri = new Uri(endPoint),
                Method = method
            };

            if (request != null) {
                requestMessage.Headers.Add("Content-Type", "application/json");
                requestMessage.Content = JsonContent.Create(request);
            }

            if (token != null) {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await client.SendAsync(requestMessage);
            
            if (response.IsSuccessStatusCode) {
                string errorMessgae = "Что-то пошло не так, повторите попытку позже";
                var error = JsonSerializer.Deserialize<Dictionary<string, string>>(await response.Content.ReadAsStringAsync())!;
                if (error.ContainsKey("Error")) {
                    errorMessgae = error["Error"];
                }
                throw new HttpRequestException(errorMessgae);
            }

            TResponse? result = await response.Content.ReadFromJsonAsync<TResponse>();
            return result!;
        }

        public async IAsyncEnumerable<string> SseAsync(string uri, string? token = null) {

        }

        public async IAsyncEnumerable<TResponse> SseAsync<TResponse>(string uri, string? token = null) {

        }
    }
}
