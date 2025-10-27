using System.ComponentModel.DataAnnotations;
using Svoi.API.Config;

namespace Svoi.API.DTO.Requests.Auth {
    public class CreateUserRequest {
        [Required(ErrorMessage = "Поле phone обязательно")]
        [RegularExpression(RegExp.Phone, ErrorMessage = "Не верный формат номера, пример: 74999999999")]
        public string phone { get; set; }

        [Required(ErrorMessage = "Поле username обязательно")]
        [StringLength(16, MinimumLength = 3, ErrorMessage = "Имя пользователя должно быть от 3 до 16 символов")]
        public string username { get; set; }

        [Required(ErrorMessage = "Поле password обязательно")]
        public string password { get; set; }
    }
}
