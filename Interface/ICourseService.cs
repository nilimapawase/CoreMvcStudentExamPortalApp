using CoreMvcStudentExamPortalApp.Models;
namespace CoreMvcStudentExamPortalApp.Interface
{
    public interface ICourseService
    {
        List<TblCourse> GetAllCourses();

        string AddCourse(TblCourse course);
    }
}
