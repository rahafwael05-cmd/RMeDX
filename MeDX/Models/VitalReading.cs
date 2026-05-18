using System;
using System.ComponentModel.DataAnnotations;

namespace HospitalMiniProject.Models
{
    public class VitalReading
    {
        [Key]
        public long VitalReadingId { get; set; }

       
        [Required]
        public long PatientId { get; set; }

       
        [Required]
        public long RecordedByNurseId { get; set; }

        [Required]
        public string ReadingType { get; set; }

        [Required]
        public string ReadingValue { get; set; }

        public string Unit { get; set; }

        public DateTime RecordedAt { get; set; } = DateTime.Now;

        public string Notes { get; set; }

      
        public Nurses Nurse { get; set; }
    }
}