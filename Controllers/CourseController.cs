using CoreMvcStudentExamPortalApp.Interface;
using CoreMvcStudentExamPortalApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoreMvcStudentExamPortalApp.Controllers
{
    public class CourseController : Controller
    {

        CoreMvcStudentExamPortalDbContext db;
        ICourseService courseService;
        public CourseController(CoreMvcStudentExamPortalDbContext db,ICourseService courseService)
        {
            this.db = db;
            this.courseService = courseService;
        }
        public IActionResult Course()
        {
            ViewData["courses"] = db.TblCourses.ToList();
            //List<TblCourse> courses = courseService.GetAllCourses();
            return View();
        }

        [HttpPost]
        public IActionResult Course(TblCourse c)
        {
            //courseService.AddCourse(c);
            db.TblCourses.Add(c);
            db.SaveChanges();
            ModelState.Clear();
            ViewBag.msg = "Course Added Successfully";
            ViewData["courses"]= db.TblCourses.ToList();
            return RedirectToAction("Course");
        }
    }
}
