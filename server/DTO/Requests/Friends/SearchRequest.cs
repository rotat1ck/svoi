using System.ComponentModel.DataAnnotations;

namespace Svoi.API.DTO.Requests.Friends {
    public class SearchRequest {
        [Required(ErrorMessage = "Поле username обязательно")]
        public string username { get; set; }
    }
}
