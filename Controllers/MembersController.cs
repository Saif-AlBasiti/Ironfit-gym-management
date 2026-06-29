using GymManagementSystem.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace GymManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MembersController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            return View(db.Members.Include("Trainer").ToList());
        }

        public ActionResult Details(int id)
        {
            var member = db.Members
                .Include("Trainer")
                .Include("Subscriptions.MembershipPlan")
                .FirstOrDefault(m => m.Id == id);
            if (member == null) return HttpNotFound();
            return View(member);
        }

        public ActionResult Create()
        {
            ViewBag.Trainers = new SelectList(
                db.Trainers, "Id", "FullName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Member member)
        {
            if (ModelState.IsValid)
            {
                member.JoinDate = DateTime.Now;
                db.Members.Add(member);
                db.SaveChanges();
                TempData["Success"] = "Member added successfully!";
                return RedirectToAction("Index");
            }
            ViewBag.Trainers = new SelectList(
                db.Trainers, "Id", "FullName");
            return View(member);
        }

        public ActionResult Edit(int id)
        {
            var member = db.Members.Find(id);
            if (member == null) return HttpNotFound();
            ViewBag.Trainers = new SelectList(
                db.Trainers, "Id", "FullName", member.TrainerId);
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Member member)
        {
            if (ModelState.IsValid)
            {
                db.Entry(member).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Success"] = "Member updated successfully!";
                return RedirectToAction("Index");
            }
            ViewBag.Trainers = new SelectList(
                db.Trainers, "Id", "FullName", member.TrainerId);
            return View(member);
        }

        public ActionResult Delete(int id)
        {
            var member = db.Members
                .Include("Trainer")
                .FirstOrDefault(m => m.Id == id);
            if (member == null) return HttpNotFound();
            return View(member);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var member = db.Members.Find(id);
            db.Members.Remove(member);
            db.SaveChanges();
            TempData["Success"] = "Member deleted!";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}