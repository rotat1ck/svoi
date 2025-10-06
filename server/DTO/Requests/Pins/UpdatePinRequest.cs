using Svoi.API.Middlewares;
using System.ComponentModel.DataAnnotations;

namespace Svoi.API.DTO.Requests.Pins {
    public class UpdatePinRequest {
        [Required(ErrorMessage = "Поле id обязательно")]
        public string id { get; set; }

        [StringLength(50, MinimumLength = 3, ErrorMessage = "Название должно быть от 3 до 50 символов в длину")]
        public string? title { get; set; }

        [StringLength(150, MinimumLength = 3, ErrorMessage = "Описание должно быть от 3 до 150 символов в длину")]
        public string? description { get; set; }
    }
}
