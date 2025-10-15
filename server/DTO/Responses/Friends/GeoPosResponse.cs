namespace Svoi.API.DTO.Responses.Friends {
    public class GeoPosResponse {
        public Guid user_id { get; set; }
        public decimal lat { get; set; }
        public decimal lon { get; set; }
        public DateTime updated_at { get; set; }
    }
}
