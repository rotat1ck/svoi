using Svoi.API.Middlewares;
using System.ComponentModel.DataAnnotations;

namespace Svoi.API.DTO.Requests.Friends {
    public class GeoPosRequest {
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
