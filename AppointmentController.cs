using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HealthCareSystem.DAL;
using HealthCareSystem.Entities;

public class AppointmentController : Controller
{
    private readonly AppDbContext _context;

    public AppointmentController(AppDbContext context)
    {
        _context = context;
    }

    // 🔹 Helper method for dropdowns
    private void LoadDropdowns()
    {
        ViewBag.Patients = new SelectList(_context.Patients, "PatientId", "Name");
        ViewBag.Doctors = new SelectList(_context.Doctors, "DoctorId", "Name");
    }

    // LIST
    public IActionResult Index(string status)
    {
        var data = _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
        {
            data = data.Where(a => a.Status == Enum.Parse<AppointmentStatus>(status));
        }

        return View(data.ToList());
    }

    // CREATE GET
    public IActionResult Create()
    {
        LoadDropdowns();
        return View();
    }

    // CREATE POST
    [HttpPost]
    public IActionResult Create(Appointment appointment)
    {
        // Rule 1: Future date only
        if (appointment.Date.Date < DateTime.Today)
        {
            ModelState.AddModelError("", "Appointment date must be today or in the future");
        }

        // Rule 2: Patient must exist
        bool patientExists = _context.Patients.Any(p => p.PatientId == appointment.PatientId);
        if (!patientExists)
        {
            ModelState.AddModelError("", "Selected patient does not exist");
        }

        // Rule 3: Doctor must exist
        bool doctorExists = _context.Doctors.Any(d => d.DoctorId == appointment.DoctorId);
        if (!doctorExists)
        {
            ModelState.AddModelError("", "Selected doctor does not exist");
        }

        // 🔥 FIXED Rule 4: Prevent duplicate booking (IGNORE cancelled appointments)
        bool exists = _context.Appointments.Any(a =>
            a.DoctorId == appointment.DoctorId &&
            a.Date.Date == appointment.Date.Date &&
            a.TimeSlot == appointment.TimeSlot &&
            a.Status != AppointmentStatus.Cancelled
        );

        if (exists)
        {
            ModelState.AddModelError("", "Doctor already has an appointment at this time slot");
        }

        if (!ModelState.IsValid)
        {
            LoadDropdowns();
            return View(appointment);
        }

        // Default status
        appointment.Status = AppointmentStatus.Booked;

        _context.Appointments.Add(appointment);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }

    // DELETE
    public IActionResult Delete(int id)
    {
        var data = _context.Appointments.Find(id);

        if (data != null)
        {
            _context.Appointments.Remove(data);
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
    public IActionResult Cancel(int id)
    {
        var appointment = _context.Appointments.FirstOrDefault(a => a.AppointmentId == id);

        if (appointment != null)
        {
            appointment.Status = AppointmentStatus.Cancelled;
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
    public IActionResult Complete(int id)
    {
        var appointment = _context.Appointments.FirstOrDefault(a => a.AppointmentId == id);

        if (appointment != null)
        {
            appointment.Status = AppointmentStatus.Completed;
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
}