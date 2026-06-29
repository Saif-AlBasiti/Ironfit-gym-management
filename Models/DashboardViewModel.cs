using System.Collections.Generic;

namespace GymManagementSystem.Models
{
    public class DashboardViewModel
    {
        public int TotalMembers { get; set; }
        public int TotalTrainers { get; set; }
        public int TotalPlans { get; set; }
        public int TotalSubscriptions { get; set; }
        public int ActiveSubscriptions { get; set; }
        public int ExpiredSubscriptions { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal MonthlyIncome { get; set; }
        public decimal WeeklyIncome { get; set; }

        public List<Member> RecentMembers { get; set; }
        public List<Subscription> RecentSubscriptions { get; set; }
        public List<MonthlyIncome> IncomePerMonth { get; set; }
        public List<PlanIncome> IncomePerPlan { get; set; }
    }

    public class MonthlyIncome
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal Amount { get; set; }
        public string MonthName
        {
            get { return new System.DateTime(Year, Month, 1).ToString("MMM yyyy"); }
        }
    }

    public class PlanIncome
    {
        public string PlanName { get; set; }
        public decimal TotalAmount { get; set; }
        public int Count { get; set; }
    }
}