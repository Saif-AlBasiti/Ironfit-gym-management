using GymManagementSystem.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using System.Web;
using System.Web.Mvc;

namespace GymManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private ApplicationSignInManager _signInManager;
        private ApplicationUserManager _userManager;
        private ApplicationDbContext db = new ApplicationDbContext();

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext
                .GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set { _userManager = value; }
        }

        public ApplicationSignInManager SignInManager
        {
            get
            {
                return _signInManager ?? HttpContext
                .GetOwinContext().Get<ApplicationSignInManager>();
            }
            private set { _signInManager = value; }
        }

        private IAuthenticationManager AuthenticationManager
        {
            get { return HttpContext.GetOwinContext().Authentication; }
        }

        // GET: Login
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid) return View(model);

            var user = UserManager.Find(model.Email, model.Password);
            if (user != null)
            {
                var identity = UserManager.CreateIdentity(
                    user, DefaultAuthenticationTypes.ApplicationCookie);
                AuthenticationManager.SignOut(
                    DefaultAuthenticationTypes.ApplicationCookie);
                AuthenticationManager.SignIn(
                    new AuthenticationProperties { IsPersistent = model.RememberMe },
                    identity);

                if (UserManager.IsInRole(user.Id, "Admin"))
                    return RedirectToAction("Index", "Home");
                else
                    return RedirectToAction("Index", "Plans");
            }

            ModelState.AddModelError("", "Invalid email or password.");
            return View(model);
        }

        // GET: Register
        public ActionResult Register()
        {
            return View();
        }

        // POST: Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName
            };

            var result = UserManager.Create(user, model.Password);
            if (result.Succeeded)
            {
                var roleManager = new RoleManager<IdentityRole>(
                    new RoleStore<IdentityRole>(db));
                if (!roleManager.RoleExists("User"))
                    roleManager.Create(new IdentityRole("User"));

                UserManager.AddToRole(user.Id, "User");

                var identity = UserManager.CreateIdentity(
                    user, DefaultAuthenticationTypes.ApplicationCookie);
                AuthenticationManager.SignIn(
                    new AuthenticationProperties { IsPersistent = false },
                    identity);

                return RedirectToAction("Index", "Plans");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error);

            return View(model);
        }

        // POST: LogOff
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            AuthenticationManager.SignOut(
                DefaultAuthenticationTypes.ApplicationCookie);
            return RedirectToAction("Index", "Home");
        }
    }
}