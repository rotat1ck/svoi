using System.ComponentModel.DataAnnotations;

namespace Svoi.API.DTO.Requests.Freinds {
    public class CreateFriendRequest {
        [Required(ErrorMessage = "Поле user_id_receiver обязательно")]
        public string user_id_receiver { get; set; }
    }
}
