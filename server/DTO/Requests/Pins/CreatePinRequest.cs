using System.ComponentModel.DataAnnotations;
using Svoi.API.Middlewares;

namespace Svoi.API.DTO.Requests.Pins {
    public class CreatePinRequest {
        [Required(ErrorMessage = "Поле title обязательно")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Название должно быть от 3 до 50 символов в длину")]
        public string title { get; set; }

        [StringLength(150, MinimumLength = 3, ErrorMessage = "Описание должно быть от 3 до 150 символов в длину")]
        public string? description { get; set; }

        [Required(ErrorMessage = "Поле lat обязательно")]
        [Range(-90, 90, ErrorMessage = "Поле lat должно представлять широту")]
        [DecimalValidator(9, 6)]
        public decimal? lat { get; set; }

        [Required(ErrorMessage = "Поле lon обязательно")]
        [Range(-180, 180, ErrorMessage = "Поле lon должно представлять долготу")]
        [DecimalValidator(9, 6)]
        public decimal? lon { get; set; }
    }
}
