using GymManagementSystem.Models;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace GymManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TrainersController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            return View(db.Trainers.Include("Members").ToList());
        }

        public ActionResult Details(int id)
        {
            var trainer = db.Trainers.Include("Members")
                .FirstOrDefault(t => t.Id == id);
            if (trainer == null) return HttpNotFound();
            return View(trainer);
        }

        public ActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Trainer trainer)
        {
            if (ModelState.IsValid)
            {
                db.Trainers.Add(trainer);
                db.SaveChanges();
                TempData["Success"] = "Trainer added!";
                return RedirectToAction("Index");
            }
            return View(trainer);
        }

        public ActionResult Edit(int id)
        {
            var trainer = db.Trainers.Find(id);
            if (trainer == null) return HttpNotFound();
            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Trainer trainer)
        {
            if (ModelState.IsValid)
            {
                db.Entry(trainer).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Success"] = "Trainer updated!";
                return RedirectToAction("Index");
            }
            return View(trainer);
        }

        public ActionResult Delete(int id)
        {
            var trainer = db.Trainers.Find(id);
            if (trainer == null) return HttpNotFound();
            return View(trainer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            db.Trainers.Remove(db.Trainers.Find(id));
            db.SaveChanges();
            TempData["Success"] = "Trainer deleted!";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}