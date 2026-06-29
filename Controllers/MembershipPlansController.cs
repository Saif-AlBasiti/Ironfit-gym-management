using GymManagementSystem.Models;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace GymManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MembershipPlansController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index() =>
            View(db.MembershipPlans.ToList());

        public ActionResult Details(int id)
        {
            var plan = db.MembershipPlans.Find(id);
            if (plan == null) return HttpNotFound();
            return View(plan);
        }

        public ActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MembershipPlan plan)
        {
            if (ModelState.IsValid)
            {
                db.MembershipPlans.Add(plan);
                db.SaveChanges();
                TempData["Success"] = "Plan created!";
                return RedirectToAction("Index");
            }
            return View(plan);
        }

        public ActionResult Edit(int id)
        {
            var plan = db.MembershipPlans.Find(id);
            if (plan == null) return HttpNotFound();
            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(MembershipPlan plan)
        {
            if (ModelState.IsValid)
            {
                db.Entry(plan).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Success"] = "Plan updated!";
                return RedirectToAction("Index");
            }
            return View(plan);
        }

        public ActionResult Delete(int id)
        {
            var plan = db.MembershipPlans.Find(id);
            if (plan == null) return HttpNotFound();
            return View(plan);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            db.MembershipPlans.Remove(db.MembershipPlans.Find(id));
            db.SaveChanges();
            TempData["Success"] = "Plan deleted!";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}