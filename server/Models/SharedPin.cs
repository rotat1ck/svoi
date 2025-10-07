using System.ComponentModel.DataAnnotations.Schema;

namespace Svoi.API.Models {
    public class SharedPin {
        [Column(TypeName = "uniqueidentifier")]
        public Guid id { get; set; }


        [Column(TypeName = "uniqueidentifier")]
        public Guid user_id { get; set; }
    }
}
