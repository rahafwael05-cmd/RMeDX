using Microsoft.EntityFrameworkCore;
using HospitalMiniProject.Models;

namespace HospitalMiniProject.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Nurses> Nurses { get; set; }
        public DbSet<PatientNurse> PatientNurses { get; set; }
        public DbSet<VitalReading> VitalReadings { get; set; }
    }
}