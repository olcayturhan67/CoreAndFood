using CoreAndFood.Data.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CoreAndFood.Controllers
{
    [AllowAnonymous]
    public class LoginController : Controller
    {
        private readonly Context c;
        public LoginController(Context context)
        {
            c=context;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Index(Admin p)
        {
            var datavalue = c.Admins.FirstOrDefault(x => x.UserName == p.UserName && x.Password == p.Password);
            if (datavalue != null)
            {
                ViewBag.Error = "Kullanıcı adınız hatalıdır...";
                new Claim(ClaimTypes.Name, p.UserName);
            }
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name,datavalue.UserName),
                new Claim(ClaimTypes.NameIdentifier,datavalue.AdminID.ToString()),
            };
            
            var useridentity = new ClaimsIdentity(claims, "Login");
            ClaimsPrincipal principal = new ClaimsPrincipal(useridentity);
            await HttpContext.SignInAsync(principal);
            return RedirectToAction("Index", "Category");



        }
        [HttpGet]
        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Login");
        }
    }
}
