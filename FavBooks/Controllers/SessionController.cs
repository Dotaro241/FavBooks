using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MyFavBook.Controllers
{
    public class SessionController : Controller
    {
        // a) Set session data
        public IActionResult SetSession()
        {
            HttpContext.Session.SetString("UserEmail", "john.doe@example.com");
            HttpContext.Session.SetInt32("UserId", 1);
            return Content("Session data has been set!");
        }

        // b) Get session data
        public IActionResult GetSession()
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            var userId = HttpContext.Session.GetInt32("UserId");

            if (string.IsNullOrEmpty(userEmail) || userId == null)
            {
                return Content("Session data not found!");
            }

            return Content($"User Email: {userEmail}, User ID: {userId}");
        }

        // c) Clear session data
        public IActionResult ClearSession()
        {
            HttpContext.Session.Clear();
            return Content("All session data has been cleared!");
        }
    }
}
