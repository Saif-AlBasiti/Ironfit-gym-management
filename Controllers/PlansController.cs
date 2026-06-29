using GymManagementSystem.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Linq;
using System.Web.Mvc;

namespace GymManagementSystem.Controllers
{
    [Authorize]
    public class PlansController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            var plans = db.MembershipPlans.ToList();
            return View(plans);
        }

        public ActionResult Subscribe(int id)
        {
            var plan = db.MembershipPlans.Find(id);
            if (plan == null) return HttpNotFound();

            var model = new PaymentViewModel
            {
                PlanId = plan.Id,
                PlanName = plan.PlanName,
                Price = plan.Price,
                DurationMonths = plan.DurationMonths
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Subscribe(PaymentViewModel model)
        {
            var plan = db.MembershipPlans.Find(model.PlanId);
            var userId = User.Identity.GetUserId();
            var user = db.Users.Find(userId) as ApplicationUser;

            if (plan == null) return HttpNotFound();

            // Get or create member
            var member = db.Members.FirstOrDefault(m => m.UserId == userId);
            if (member == null)
            {
                member = new Member
                {
                    FullName = user != null ? user.FullName : User.Identity.Name,
                    Email = user != null ? user.Email : User.Identity.Name,
                    Phone = "",
                    Gender = "",
                    DateOfBirth = null,
                    JoinDate = DateTime.Now,
                    UserId = userId
                };
                db.Members.Add(member);
                db.SaveChanges();
            }

            // Generate transaction ID
            var transactionId = "TXN-" + Guid.NewGuid()
                .ToString().Substring(0, 8).ToUpper();

            // Use selected payment method or default to Cash
            var paymentMethod = string.IsNullOrEmpty(model.PaymentMethod)
                ? "Cash" : model.PaymentMethod;

            var subscription = new Subscription
            {
                MemberId = member.Id,
                MembershipPlanId = model.PlanId,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddMonths(plan.DurationMonths),
                IsActive = true,
                AmountPaid = plan.Price,
                PaymentMethod = paymentMethod,
                TransactionId = transactionId
            };

            db.Subscriptions.Add(subscription);
            db.SaveChanges();

            TempData["Success"] = "Payment successful!";
            TempData["TransactionId"] = transactionId;
            TempData["PlanName"] = plan.PlanName;
            TempData["Amount"] = plan.Price.ToString("N0");

            return RedirectToAction("Success");
        }

        public ActionResult Success()
        {
            return View();
        }

        public ActionResult MySubscriptions()
        {
            var userId = User.Identity.GetUserId();
            var member = db.Members.FirstOrDefault(m => m.UserId == userId);
            if (member == null)
                return View(new System.Collections.Generic.List<Subscription>());

            var subs = db.Subscriptions
                .Include("MembershipPlan")
                .Where(s => s.MemberId == member.Id)
                .OrderByDescending(s => s.StartDate)
                .ToList();
            return View(subs);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}