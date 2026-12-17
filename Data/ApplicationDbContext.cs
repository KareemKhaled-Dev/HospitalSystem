using HospitalSystem.Models;
using Microsoft.EntityFrameworkCore;
namespace HospitalSystem.Data;
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Doctor>().HasData(
            new Doctor { Id = 1, Name = "Dr. Ahmed", Specialization = "Cardiology" },
            new Doctor { Id = 2, Name = "Dr. Sara", Specialization = "Dermatology" },
            new Doctor { Id = 3, Name = "Dr. Mahmoud", Specialization = "Pediatrics" },
            new Doctor { Id = 4, Name = "Dr. Mona", Specialization = "Neurology" },
            new Doctor { Id = 5, Name = "Dr. Omar", Specialization = "Cardiology" },
            new Doctor { Id = 6, Name = "Dr. Nour", Specialization = "Dentistry" });
    }
}
