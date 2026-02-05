using ActorsManagement.Filters;
using ActorsManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace ActorsManagement.Controllers
{
    [LogFilter]
    public class LoginController : Controller
    {
        public IActionResult SignIn()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SignIn(User u)
        {
            if (ModelState.IsValid)
            {
               if(u.UserName == "vivek" && u.Password == "chakka")
                {
                    HttpContext.Session.SetString("UserName", u.UserName);
                    return Redirect("/Home/Index");
                }

                return View(u);
            }

            return View(u);
        }



        public IActionResult SignOut()
        {
            HttpContext.Session.Remove("UserName");
            return Redirect("/Login/SignIn");
        }
    }
}
