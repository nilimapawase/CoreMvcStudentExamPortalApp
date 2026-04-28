using Microsoft.AspNetCore.Mvc;

namespace CoreMvcStudentExamPortalApp.Controllers
{
    public class AdminController : Controller
    {
        [Route("Admin")]
        public IActionResult Course()
        {
            return View();
        }
        public IActionResult Topic()
        {
            return View();
        }
        public IActionResult TopicContent()
        {
            return View();
        }
        public IActionResult Question()
        {
            return View();
        }
        public IActionResult Exam()
        {
            return View();
        }
        public IActionResult Student()
        {
            return View();
        }
    }
}
