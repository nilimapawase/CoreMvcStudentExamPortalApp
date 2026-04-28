using Microsoft.AspNetCore.Mvc;

namespace CoreMvcStudentExamPortalApp.Controllers
{
    public class ExamController : Controller
    {
        public IActionResult Exam()
        {
            return View();
        }
    }
}
