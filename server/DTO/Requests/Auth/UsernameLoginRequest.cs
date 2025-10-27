using Svoi.API.Config;
using System.ComponentModel.DataAnnotations;

namespace Svoi.API.DTO.Requests.Auth {
    public class UsernameLoginRequest {
        [Required(ErrorMessage = "Поле username обязательно")]
        [StringLength(16, MinimumLength = 3, ErrorMessage = "Имя пользователя должно быть от 3 до 16 символов")]
        public string username { get; set; }

        [Required(ErrorMessage = "Поле password обязательно")]
        public string password { get; set; }
    }
}
