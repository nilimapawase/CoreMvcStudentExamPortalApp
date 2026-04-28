using System;
using System.Collections.Generic;

namespace CoreMvcStudentExamPortalApp.Models;

public partial class TblTopicContent
{
    public int ContentId { get; set; }

    public string? ContentName { get; set; }

    public int? TopicId { get; set; }

    public virtual TblTopic? Topic { get; set; }
}
