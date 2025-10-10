using System.ComponentModel.DataAnnotations;

namespace Svoi.API.DTO.Requests.Pins {
    public class CreateSharedPinRequest {
        [Required(ErrorMessage = "Поле pin_id обязательно")]
        public string pin_id { get; set; }

        [Required(ErrorMessage = "Поле user_id обязательно")]
        public string user_id { get; set; }
    }
}
