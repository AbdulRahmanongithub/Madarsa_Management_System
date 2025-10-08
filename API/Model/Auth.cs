using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MMSAPI.Model
{
    public class Auth
    {
        // DTO (Data Transfer Object)


        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string loginID { get; set; }

        [Required]
        [MaxLength(50)]
        [PasswordPropertyText]
        public string Password { get; set; }


        public int? userTypeID { get; set; }
        public bool isActive { get; set; }

        [MaxLength(50)]
        public string? created_By { get; set; }
        public DateTime? created_On { get; set; }


        [MaxLength(50)]
        public string? modified_By { get; set; }
        public DateTime? modified_On { get; set; }

    }
}
