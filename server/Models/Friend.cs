using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Svoi.API.Enums;

namespace Svoi.API.Models {
    public class Friend {
        [Key]
        [Column(TypeName = "uniqueidentifier")]
        public Guid id { get; set; } = Guid.NewGuid();


        [Column(TypeName = "uniqueidentifier")]
        public Guid user_id_requester { get; set; }


        [Column(TypeName = "uniqueidentifier")]
        public Guid user_id_receiver { get; set; }


        [Column(TypeName = "int")]
        public int status { get; set; } = (int)InviteStatusesEnum.Send;


        [Column(TypeName = "datetime")]
        public DateTime сreated_at { get; set; } = DateTime.UtcNow;


        [Column(TypeName = "datetime")]
        public DateTime updated_at { get; set; } = DateTime.UtcNow;
    }
}
