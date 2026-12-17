using System.ComponentModel.DataAnnotations;
namespace HospitalSystem.Models;
public class Appointment
{
    public int Id { get; set; }
    [Required] public string PatientName { get; set; } = "";
    [Required] public DateOnly? Date { get; set; }
    [Required] public TimeOnly? Time { get; set; }
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
}
