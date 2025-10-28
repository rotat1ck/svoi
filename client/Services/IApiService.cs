namespace rodnie.Services {
    internal interface IApiService {
        /// <summary>
        /// Выполняет HTTP запрос по указанному типу
        /// Принимает uri в ввиде: api/v...
        /// Отравляет <typeparamref name="TRequest"/> в теле запроса
        /// </summary>
        /// <typeparam name="TRequest"></typeparam>
        /// <typeparam name="TResponse"></typeparam>
        /// <returns>Сериализованный объект <typeparamref name="TResponse"/></returns>
        Task<TResponse> HttpAsync<TRequest, TResponse>(HttpMethod method, string uri, TRequest? request, string? token = null);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="uri"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        IAsyncEnumerable<string> SseAsync(string uri, string? token = null);

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="uri"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        IAsyncEnumerable<TResponse> SseAsync<TResponse>(string uri, string? token = null);
    }
}
