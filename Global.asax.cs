using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace GymManagementSystem
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            // Force seed admin on startup
            using (var context = new GymManagementSystem.Models.ApplicationDbContext())
            {
                var roleManager = new Microsoft.AspNet.Identity.RoleManager
                    <Microsoft.AspNet.Identity.EntityFramework.IdentityRole>(
                    new Microsoft.AspNet.Identity.EntityFramework.RoleStore
                    <Microsoft.AspNet.Identity.EntityFramework.IdentityRole>(context));

                var userManager = new Microsoft.AspNet.Identity.UserManager
                    <GymManagementSystem.Models.ApplicationUser>(
                    new Microsoft.AspNet.Identity.EntityFramework.UserStore
                    <GymManagementSystem.Models.ApplicationUser>(context));

                if (!roleManager.RoleExists("Admin"))
                    roleManager.Create(
                        new Microsoft.AspNet.Identity.EntityFramework
                        .IdentityRole("Admin"));

                if (!roleManager.RoleExists("User"))
                    roleManager.Create(
                        new Microsoft.AspNet.Identity.EntityFramework
                        .IdentityRole("User"));

                string adminEmail = "admin@ironfit.com";
                string adminPassword = "Admin@123";

                if (userManager.FindByEmail(adminEmail) == null)
                {
                    var admin = new GymManagementSystem.Models.ApplicationUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        FullName = "IRONFIT Admin",
                        EmailConfirmed = true
                    };
                    userManager.Create(admin, adminPassword);
                    userManager.AddToRole(admin.Id, "Admin");
                }
            }
        }
    }
}
