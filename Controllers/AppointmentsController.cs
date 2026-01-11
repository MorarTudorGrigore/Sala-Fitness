using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalaFitness.Data;
using SalaFitness.Models;
using System.Linq;
using System.Threading.Tasks;

namespace SalaFitness.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly AppDbContext _context;

        public AppointmentsController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var data = _context.Appointments
                .Include(a => a.Member)
                .Include(a => a.Trainer);
            return View(await data.ToListAsync());
        }

        public IActionResult Create()
        {
            LoadDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                _context.Appointments.Add(appointment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            LoadDropdowns();
            return View(appointment);
        }

        private void LoadDropdowns()
        {
            var members = _context.Members.ToList();
            var trainers = _context.Trainers.ToList();

            ViewBag.MemberId = new SelectList(members, "MemberId", "FirstName");
            ViewBag.TrainerId = new SelectList(trainers, "TrainerId", "FirstName");
        }



        [HttpPost("api/appointments/create")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> CreateFromMobile([FromBody] MobileAppointmentRequest request)
        {
            if (request == null) return BadRequest("Date invalide");


            var member = _context.Members.FirstOrDefault();
            var trainer = _context.Trainers.FirstOrDefault();

            if (member == null || trainer == null)
            {
                return BadRequest("Nu există membri sau antrenori în baza de date.");
            }


            var appointment = new Appointment
            {

                AppointmentDate = request.Date,

                MemberId = member.MemberId,
                TrainerId = trainer.TrainerId,

                Notes = $"Programare creată de pe mobil de utilizatorul: {request.Username}"
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Programare salvată cu succes!" });
        }
    }

    public class MobileAppointmentRequest
    {
        public DateTime Date { get; set; }
        public string Username { get; set; }
    }
}