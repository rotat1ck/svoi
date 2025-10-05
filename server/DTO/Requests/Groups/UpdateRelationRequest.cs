using System.ComponentModel.DataAnnotations;

namespace Svoi.API.DTO.Requests.Groups {
    public class UpdateRelationRequest {
        [Required(ErrorMessage = "Поле id обязательно")]
        public string id { get; set; }

        [Required(ErrorMessage = "Поле status обязательно")]
        public int? status { get; set; }
    }
}
