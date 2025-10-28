using System.ComponentModel.DataAnnotations;
using svoi.Utilities;

namespace svoi.DTO.Requests.Auth {
    class RegisterRequest {
        [Required(ErrorMessage = "Поле phone обязательно")]
        [RegularExpression(RegExp.Phone, ErrorMessage = "Не верный формат номера")]
        public string phone { get; set; }

        [Required(ErrorMessage = "Поле password обязательно")]
        public string password { get; set; }
    }
}
