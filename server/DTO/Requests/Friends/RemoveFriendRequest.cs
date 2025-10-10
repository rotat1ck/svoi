using System.ComponentModel.DataAnnotations;

namespace Svoi.API.DTO.Requests.Freinds {
    public class RemoveFriendRequest {
        [Required(ErrorMessage = "Поле id обязательно")]
        public string id { get; set; }
    }
}
