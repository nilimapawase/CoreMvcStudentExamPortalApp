using CoreMvcStudentExamPortalApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoreMvcStudentExamPortalApp.Controllers
{
    public class TopicController : Controller
    {
        CoreMvcStudentExamPortalDbContext db;

        public TopicController(CoreMvcStudentExamPortalDbContext db)
        {
            this.db = db;
        }
        public IActionResult Topic()
        {
            ViewData["topics"] = db.TblTopics.ToList();
            return View();
        }


        [HttpPost]
        public IActionResult Topic(TblTopic t)
        {
            db.TblTopics.Add(t);
            db.SaveChanges();
            ModelState.Clear();
            ViewBag.msg = "Topic Added Successfully";
            ViewData["topics"] = db.TblCourses.ToList();
            return RedirectToAction("Topic");
        }
    }
}
