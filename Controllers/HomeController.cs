using HospitalSystem.Data;
using HospitalSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace HospitalSystem.Controllers;
public class HomeController : Controller
{
    private readonly ApplicationDbContext db;
    public HomeController(ApplicationDbContext db) { this.db = db; }
    public IActionResult Index() => View();
    public IActionResult Doctors(string? name, string? specialization, int page = 1)
    {
        var doctors = db.Doctors.AsQueryable();
        if (!string.IsNullOrWhiteSpace(name)) doctors = doctors.Where(d => d.Name.Contains(name));
        if (!string.IsNullOrWhiteSpace(specialization)) doctors = doctors.Where(d => d.Specialization.Contains(specialization));
        int pageSize = 3;
        int totalPages = Math.Max(1, (int)Math.Ceiling(doctors.Count() / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);
        ViewBag.Page = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.Name = name;
        ViewBag.Specialization = specialization;
        return View(doctors.OrderBy(d => d.Id).Skip((page - 1) * pageSize).Take(pageSize).ToList());
    }
    [HttpGet]
    public IActionResult Book(int id)
    {
        var doctor = db.Doctors.Find(id);
        if (doctor == null) return NotFound();
        ViewBag.DoctorName = doctor.Name;
        return View(new Appointment { DoctorId = id });
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Book(Appointment appointment)
    {
        var doctor = db.Doctors.Find(appointment.DoctorId);
        if (doctor == null) return NotFound();
        ViewBag.DoctorName = doctor.Name;
        if (!ModelState.IsValid) return View(appointment);
        db.Appointments.Add(appointment);
        db.SaveChanges();
        return RedirectToAction(nameof(Appointments));
    }
    public IActionResult Appointments()
    {
        return View(db.Appointments.Include(a => a.Doctor).OrderBy(a => a.Date).ThenBy(a => a.Time).ToList());
    }
}
