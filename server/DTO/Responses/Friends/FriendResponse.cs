namespace Svoi.API.DTO.Responses.Friends {
    public class FriendResponse {
        public Guid id { get; set; }
        public Guid user_id_requester { get; set; }
        public Guid user_id_receiver { get; set; }
        public int status { get; set; }
    }
}
