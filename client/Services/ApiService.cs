namespace svoi.Services {
    class ApiService {
        protected readonly HttpClient client;

        public ApiService(HttpClient client) {
            this.client = client;
        }


    }
}
