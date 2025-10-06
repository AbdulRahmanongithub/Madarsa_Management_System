using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MMSAPI.Model
{
    public class Student
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]   
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        [Required]
        public byte Age { get; set; }

        [Required]
        [MaxLength(50)]
        public string Standard { get; set; }

        [Required]
        [MaxLength(50)]
        public string FatherName { get; set; }

        [Required]
        [MaxLength(100)]
        public string MotherName { get; set; }

        [Required]
        [MinLength(10)]
        [MaxLength(15)]
        public string MobileNumber { get; set; }

        [Required]
        [MaxLength(200)]
        public string address { get; set; }

        [Required]
        [MaxLength(100)]
        public string location { get; set; }

        [Required]
        public bool isExperienced { get; set; }

        [Required]
        public bool isKnowTajweedh { get; set; }

        public DateTime availableTimeFrom { get; set; }

        public DateTime availableTimeTo { get; set; }


    }
}
