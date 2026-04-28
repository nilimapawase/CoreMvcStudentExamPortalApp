using CoreMvcStudentExamPortalApp.Interface;
using CoreMvcStudentExamPortalApp.Models;

namespace CoreMvcStudentExamPortalApp.Implementation
{
    public class TopicService : ITopicService
    {
        CoreMvcStudentExamPortalDbContext db;

        public TopicService(CoreMvcStudentExamPortalDbContext db)
        {
            this.db = db;
        }

        public string AddTopic(TblTopic topic)
        {
            List<TblTopic> topics = new List<TblTopic>();
            TblTopic newtopics = new TblTopic
            {
                TopicId = topic.TopicId,
                TopicName = topic.TopicName
            };
            db.Add(newtopics);
            db.SaveChanges();
            return "Topics Added Successfully";
        }

        public List<TblTopic> GetAllTopic()
        {
            List<TblTopic> topics = new List<TblTopic>();
            topics = db.TblTopics.ToList();
            return topics;
        }
    }
}
