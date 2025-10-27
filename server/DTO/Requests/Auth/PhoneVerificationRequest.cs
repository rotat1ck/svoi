using Svoi.API.Config;
using System.ComponentModel.DataAnnotations;

namespace Svoi.API.DTO.Requests.Auth {
    public class PhoneVerificationRequest {
        [Required(ErrorMessage = "Поле phone обязательно")]
        [RegularExpression(RegExp.Phone, ErrorMessage = "Не верный формат номера, пример: 74999999999")]
        public string phone { get; set; }
    }
}
