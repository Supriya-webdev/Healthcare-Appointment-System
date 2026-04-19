using Microsoft.AspNetCore.Mvc;
using HealthCareSystem.DAL;
using HealthCareSystem.Entities;
using System.Linq;

namespace HealthCareSystem.Web.Controllers
{
    public class DoctorController : Controller
    {
        private readonly AppDbContext _context;

        public DoctorController(AppDbContext context)
        {
            _context = context;
        }

        // LIST
        public IActionResult Index()
        {
            var doctors = _context.Doctors.ToList();
            return View(doctors);
        }

        // CREATE GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(Doctor doctor)
        {
            _context.Doctors.Add(doctor);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // EDIT GET
        public IActionResult Edit(int id)
        {
            var doctor = _context.Doctors.Find(id);
            return View(doctor);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(Doctor doctor)
        {
            _context.Doctors.Update(doctor);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var doctor = _context.Doctors.Find(id);

            if (doctor != null)
            {
                _context.Doctors.Remove(doctor);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}