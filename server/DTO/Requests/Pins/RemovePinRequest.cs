using System.ComponentModel.DataAnnotations;

namespace Svoi.API.DTO.Requests.Pins {
    public class RemovePinRequest {
        [Required(ErrorMessage = "Поле id обязательно")]
        public string id { get; set; }
    }
}
