using System.ComponentModel.DataAnnotations;

namespace HospitalMiniProject.Models
{
    public class Nurses
    {
        [Key]
        public long NurseId { get; set; }

        [Required]
        public string LicenseNumber { get; set; }
    }
}
namespace MeDX.Models
{
    public class Nurse
    {
    }
}
