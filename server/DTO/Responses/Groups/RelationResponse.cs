namespace Svoi.API.DTO.Responses.Groups {
    public class RelationResponse {
        public Guid id { get; set; }
        public int status { get; set; }
        public Guid group_id { get; set; }
        public Guid user_id { get; set; }
    }
}
