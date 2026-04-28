using Microsoft.AspNetCore.Mvc;

namespace CoreMvcStudentExamPortalApp.Controllers
{
    public class QuestionController : Controller
    {
        public IActionResult Question()
        {
            return View();
        }
    }
}
