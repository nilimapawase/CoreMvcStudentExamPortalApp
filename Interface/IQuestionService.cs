using CoreMvcStudentExamPortalApp.Models;

namespace CoreMvcStudentExamPortalApp.Interface
{
    public interface IQuestionService
    {
        List<TblContentQuestion> GetAllTopicContentQuestion();

        string AddTopicContentQuestion(TblContentQuestion question);
    }
}
