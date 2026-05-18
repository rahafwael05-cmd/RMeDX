using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalMiniProject.Models
{
    public class PatientNurse
    {
        [Key]
        public long PatientNurseId { get; set; }

        
        [Required]
        public long PatientId { get; set; }

        
        [Required]
        public long NurseId { get; set; }

        
        public DateTime AssignedAt { get; set; } = DateTime.Now;

       
        public bool IsPrimary { get; set; } = false;

        
        public Nurses Nurse { get; set; }
    }
}