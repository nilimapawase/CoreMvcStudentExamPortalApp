using CoreMvcStudentExamPortalApp.Models;

namespace CoreMvcStudentExamPortalApp.Interface
{
    public interface IContentService
    {
        List<TblTopicContent> GetAllTopicContent();
        List<TblTopicContent> GetAllTopics();
        string AddTopicContent(TblTopicContent content);
    }
}
