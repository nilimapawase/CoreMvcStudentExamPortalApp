using System;
using System.Collections.Generic;

namespace CoreMvcStudentExamPortalApp.Models;

public partial class TblExamQuestion
{
    public int ExamQuestionId { get; set; }

    public int? ExamId { get; set; }

    public int? QuestionId { get; set; }

    public int? SubmittedOptionNumber { get; set; }

    public virtual TblExam? Exam { get; set; }

    public virtual TblContentQuestion? Question { get; set; }
}
