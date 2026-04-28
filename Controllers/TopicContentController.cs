using CoreMvcStudentExamPortalApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoreMvcStudentExamPortalApp.Controllers
{
    public class TopicContentController : Controller
    {
        CoreMvcStudentExamPortalDbContext db;
        public TopicContentController(CoreMvcStudentExamPortalDbContext db)
        {
            this.db = db;
        }

        public IActionResult TopicContent()
        {

            ViewData["topics"] = GetAllTopics();
            return View();
        }
        public IActionResult ContentQuestion()
        {
            return View();
        }
        public JsonResult GetTopics()
        {
            List<TblTopic> lst = db.TblTopics.ToList();
            return Json(lst);
        }

        [HttpPost]
        public string AddTopicContent([FromBody] TblTopic t)
        {
            foreach (TblTopicContent c in t.TblTopicContents.ToList())
            {
                c.TopicId = t.TopicId;
                db.TblTopicContents.Add(c);
                db.SaveChanges();
            }
            return "Topic Contents added successfully";
        }

        public List<TblTopic> GetAllTopics()
        {
            List<TblTopic> lst = new List<TblTopic>();
            foreach (TblTopic t in db.TblTopics.ToList())
            {
                List<TblTopicContent> contents = db.TblTopicContents.Where(e => e.TopicId.Equals(t.TopicId)).ToList();
                t.TblTopicContents = contents;
                lst.Add(t);
            }
            return lst;
        }
    }
}
