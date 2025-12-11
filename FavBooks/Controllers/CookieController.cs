using Microsoft.AspNetCore.Mvc;

namespace MyFavBook.Controllers
{
    public class CookieController : Controller
    {
        // a) Set a cookie
        public IActionResult SetCookie()
        {
            Response.Cookies.Append("UserName", "JohnDoe", new CookieOptions
            {
                Expires = DateTime.Now.AddMinutes(30)
            });
            return Content("Cookie has been set!");
        }

        // b) Get a cookie
        public IActionResult GetCookie()
        {
            var userName = Request.Cookies["UserName"];

            if (string.IsNullOrEmpty(userName))
            {
                return Content("Cookie not found!");
            }

            return Content($"Cookie Value: {userName}");
        }

        // c) Delete a cookie
        public IActionResult DeleteCookie()
        {
            Response.Cookies.Delete("UserName");
            return Content("Cookie has been deleted!");
        }

        // Optional: store user preferences
        public IActionResult SetPreferences(string theme)
        {
            Response.Cookies.Append("PreferredTheme", theme, new CookieOptions
            {
                Expires = DateTime.Now.AddDays(7)
            });

            return Content($"Preferred theme '{theme}' has been saved!");
        }

        public IActionResult GetPreferences()
        {
            var theme = Request.Cookies["PreferredTheme"] ?? "Default";
            return Content($"Your preferred theme is: {theme}");
        }
    }
}
