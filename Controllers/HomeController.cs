using GymManagementSystem.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace GymManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            if (!Request.IsAuthenticated)
                return View("Landing");

            if (User.IsInRole("Admin"))
            {
                var now = DateTime.Now;
                var vm = new DashboardViewModel
                {
                    TotalMembers = db.Members.Count(),
                    TotalTrainers = db.Trainers.Count(),
                    TotalPlans = db.MembershipPlans.Count(),
                    TotalSubscriptions = db.Subscriptions.Count(),
                    ActiveSubscriptions = db.Subscriptions.Count(s => s.IsActive),
                    ExpiredSubscriptions = db.Subscriptions.Count(s => !s.IsActive),
                    TotalIncome = db.Subscriptions
                        .Sum(s => (decimal?)s.AmountPaid) ?? 0,
                    MonthlyIncome = db.Subscriptions
                        .Where(s => s.StartDate.Month == now.Month
                                 && s.StartDate.Year == now.Year)
                        .Sum(s => (decimal?)s.AmountPaid) ?? 0,
                    WeeklyIncome = db.Subscriptions
                        .Where(s => s.StartDate >= DbFunctions.AddDays(now, -7))
                        .Sum(s => (decimal?)s.AmountPaid) ?? 0,

                    RecentMembers = db.Members
                        .OrderByDescending(m => m.JoinDate)
                        .Take(5).ToList(),

                    RecentSubscriptions = db.Subscriptions
                        .Include("Member").Include("MembershipPlan")
                        .OrderByDescending(s => s.StartDate)
                        .Take(5).ToList(),

                    IncomePerMonth = db.Subscriptions
                        .GroupBy(s => new { s.StartDate.Year, s.StartDate.Month })
                        .Select(g => new MonthlyIncome
                        {
                            Year = g.Key.Year,
                            Month = g.Key.Month,
                            Amount = g.Sum(s => s.AmountPaid)
                        })
                        .OrderBy(x => x.Year).ThenBy(x => x.Month)
                        .ToList(),

                    IncomePerPlan = db.Subscriptions
                        .Include("MembershipPlan")
                        .GroupBy(s => s.MembershipPlan.PlanName)
                        .Select(g => new PlanIncome
                        {
                            PlanName = g.Key,
                            TotalAmount = g.Sum(s => s.AmountPaid),
                            Count = g.Count()
                        }).ToList()
                };
                return View("Dashboard", vm);
            }

            return RedirectToAction("Index", "Plans");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}