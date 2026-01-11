using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SalaFitness.Data;
using SalaFitness.Models;
using System.Linq;

namespace SalaFitness.Controllers
{
    public class MembersController : Controller
    {
        private readonly AppDbContext _context;
        public MembersController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var members = _context.Members.ToList();
            return View(members);
        }

        public IActionResult Create()
        {
            ViewBag.SubscriptionId = new SelectList(_context.Subscriptions, "SubscriptionId", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Member member)
        {
            if (ModelState.IsValid)
            {
                _context.Members.Add(member);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.SubscriptionId = new SelectList(_context.Subscriptions, "SubscriptionId", "Name", member.SubscriptionId);
            return View(member);
        }

        public IActionResult Edit(int id)
        {
            var member = _context.Members.Find(id);
            if (member == null) return NotFound();
            ViewBag.SubscriptionId = new SelectList(_context.Subscriptions, "SubscriptionId", "Name", member.SubscriptionId);
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Member member)
        {
            if (ModelState.IsValid)
            {
                _context.Members.Update(member);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.SubscriptionId = new SelectList(_context.Subscriptions, "SubscriptionId", "Name", member.SubscriptionId);
            return View(member);
        }

        public IActionResult Delete(int id)
        {
            var member = _context.Members.Find(id);
            if (member == null) return NotFound();
            return View(member);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var member = _context.Members.Find(id);
            if (member != null)
            {
                _context.Members.Remove(member);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
