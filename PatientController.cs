using Microsoft.AspNetCore.Mvc;
using HealthCareSystem.DAL;
using HealthCareSystem.Entities;
using System.Linq;

namespace HealthCareSystem.Web.Controllers
{
    public class PatientController : Controller
    {
        private readonly AppDbContext _context;

        public PatientController(AppDbContext context)
        {
            _context = context;
        }

        // LIST
        public IActionResult Index()
        {
            var patients = _context.Patients.ToList();
            return View(patients);
        }

        // CREATE GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(Patient patient)
        {
            if (!ModelState.IsValid)
            {
                return View(patient);
            }

            // Unique Phone Check
            if (_context.Patients.Any(p => p.PhoneNumber == patient.PhoneNumber))
            {
                ModelState.AddModelError("", "Phone number already exists");
                return View(patient);
            }

            _context.Patients.Add(patient);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // EDIT GET
        public IActionResult Edit(int id)
        {
            var patient = _context.Patients.Find(id);
            return View(patient);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(Patient patient)
        {
            if (!ModelState.IsValid)
            {
                return View(patient);
            }

            _context.Patients.Update(patient);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var patient = _context.Patients.Find(id);
            if (patient != null)
            {
                _context.Patients.Remove(patient);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}