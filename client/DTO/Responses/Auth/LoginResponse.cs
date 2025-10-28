namespace svoi.DTO.Responses.Auth {
    class LoginResponse {
        public string token { get; set; }
        public Guid id { get; set; }
        public string phone { get; set; }
    }
}
