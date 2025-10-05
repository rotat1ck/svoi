using System.ComponentModel.DataAnnotations;

namespace Svoi.API.DTO.Requests.Groups {
    public class RemoveRelationRequest {
        [Required(ErrorMessage = "Поле id обязательно")]
        public string id { get; set; }
    }
}
