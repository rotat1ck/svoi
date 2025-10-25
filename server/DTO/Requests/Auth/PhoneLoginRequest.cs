using System.ComponentModel.DataAnnotations;
using Svoi.API.Config;

namespace Svoi.API.DTO.Requests.Auth {
    public class PhoneLoginRequest {
        [Required(ErrorMessage = "Поле phone обязательно")]
        [RegularExpression(RegExp.Phone, ErrorMessage = "Не верный формат номера, пример: 74999999999")]
        public string phone { get; set; }

        [Required(ErrorMessage = "Поле password обязательно")]
        public string password { get; set; }
    }
}
