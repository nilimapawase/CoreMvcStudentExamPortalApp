using System;
using System.Collections.Generic;

namespace CoreMvcStudentExamPortalApp.Models;

public partial class TblTopic
{
    public int TopicId { get; set; }

    public string? TopicName { get; set; }

    public virtual ICollection<TblCourseTopic> TblCourseTopics { get; set; } = new List<TblCourseTopic>();

    public virtual ICollection<TblTopicContent> TblTopicContents { get; set; } = new List<TblTopicContent>();
}
