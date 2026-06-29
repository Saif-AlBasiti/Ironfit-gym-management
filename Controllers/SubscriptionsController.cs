using GymManagementSystem.Models;
using System.Linq;
using System.Web.Mvc;

namespace GymManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SubscriptionsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            var subs = db.Subscriptions
                .Include("Member")
                .Include("MembershipPlan")
                .OrderByDescending(s => s.StartDate)
                .ToList();
            return View(subs);
        }

        public ActionResult Details(int id)
        {
            var sub = db.Subscriptions
                .Include("Member")
                .Include("MembershipPlan")
                .FirstOrDefault(s => s.Id == id);
            if (sub == null) return HttpNotFound();
            return View(sub);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}