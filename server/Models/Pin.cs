using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Svoi.API.Models {
    public class Pin {
        [Key]
        [Column(TypeName = "uniqueidentifier")]
        public Guid id { get; set; } = Guid.NewGuid();


        [Column(TypeName = "uniqueidentifier")]
        public Guid owner_user_id { get; set; }


        [Column(TypeName = "nvarchar(50)")]
        public string title { get; set; }


        [Column(TypeName = "nvarchar(150)")]
        public string? description { get; set; }


        [Column(TypeName = "decimal(9, 6)")]
        public decimal lat { get; set; }


        [Column(TypeName = "decimal(9, 6)")]
        public decimal lon { get; set; }


        [Column(TypeName = "datetime")]
        public DateTime сreated_at { get; set; } = DateTime.UtcNow;


        [Column(TypeName = "datetime")]
        public DateTime updated_at { get; set; } = DateTime.UtcNow;
    }
}
