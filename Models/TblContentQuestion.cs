using System;
using System.Collections.Generic;

namespace CoreMvcStudentExamPortalApp.Models;

public partial class TblContentQuestion
{
    public int QuestionId { get; set; }

    public string? QuestionName { get; set; }

    public string? Question { get; set; }

    public string? Option1 { get; set; }

    public string? Option2 { get; set; }

    public string? Option3 { get; set; }

    public string? Option4 { get; set; }

    public int? CorrectOptionNumber { get; set; }

    public virtual ICollection<TblExamQuestion> TblExamQuestions { get; set; } = new List<TblExamQuestion>();
}
