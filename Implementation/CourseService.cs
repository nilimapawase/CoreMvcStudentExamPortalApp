using CoreMvcStudentExamPortalApp.Interface;
using CoreMvcStudentExamPortalApp.Models;

namespace CoreMvcStudentExamPortalApp.Implementation
{
    public class CourseService : ICourseService
    {
        CoreMvcStudentExamPortalDbContext db;

        public CourseService(CoreMvcStudentExamPortalDbContext db)
        {
            this.db = db;
        }
        public string AddCourse(TblCourse course)
        {
            List<TblCourse> courses = new List<TblCourse>();
            TblCourse newCourse = new TblCourse
            {
                CourseId = course.CourseId,
                CourseName = course.CourseName
            };
            db.Add(newCourse);
            db.SaveChanges();
            return "Course Added Successfully";

        }

        public List<TblCourse> GetAllCourses()
        {
            List<TblCourse> courses = new List<TblCourse>();
            courses = db.TblCourses.ToList();
            return courses;
        }
    }
}
