using System.ComponentModel.DataAnnotations;

namespace Svoi.API.DTO.Requests.Groups {
    public class CreateRelationRequest {
        [Required(ErrorMessage = "Поле user_id обязательно")]
        public string user_id { get; set; }

        [Required(ErrorMessage = "Поле group_id обязательно")]
        public string group_id { get; set; }
    }
}
