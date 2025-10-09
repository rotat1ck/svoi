using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Svoi.API.Models {
    public class SharedPin {
        [Key]
        [Column(TypeName = "uniqueidentifier")]
        public Guid id { get; set; } = Guid.NewGuid();


        [Column(TypeName = "uniqueidentifier")]
        public Guid pin_id { get; set; }


        [Column(TypeName = "uniqueidentifier")]
        public Guid user_id { get; set; }


        [Column(TypeName = "datetime")]
        public DateTime сreated_at { get; set; } = DateTime.UtcNow;
    }
}
