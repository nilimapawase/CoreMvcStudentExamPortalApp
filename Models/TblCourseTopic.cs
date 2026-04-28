using System;
using System.Collections.Generic;

namespace CoreMvcStudentExamPortalApp.Models;

public partial class TblCourseTopic
{
    public int CourseTopicId { get; set; }

    public string? CourseTopicName { get; set; }

    public int? TopicId { get; set; }

    public virtual TblTopic? Topic { get; set; }
}
