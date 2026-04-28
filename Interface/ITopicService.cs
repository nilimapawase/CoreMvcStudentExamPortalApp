using CoreMvcStudentExamPortalApp.Models;

namespace CoreMvcStudentExamPortalApp.Interface
{
    public interface ITopicService
    {
        List<TblTopic> GetAllTopic();

        string AddTopic(TblTopic topic);
    }
}
