namespace Svoi.API.DTO.Responses.Pins {
    public class PinResponse {
        public Guid id { get; set; }
        public Guid owner_user_id { get; set; }
        public string title { get; set; }
        public string? description { get; set; }
        public decimal lat { get; set; }
        public decimal lon { get; set; }
    }
}
