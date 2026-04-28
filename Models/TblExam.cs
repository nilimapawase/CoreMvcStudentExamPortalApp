using System;
using System.Collections.Generic;

namespace CoreMvcStudentExamPortalApp.Models;

public partial class TblExam
{
    public int ExamId { get; set; }

    public DateTime? ExamStartTime { get; set; }

    public DateTime? ExamEndTime { get; set; }

    public int? StudentId { get; set; }

    public int? TotalQuestions { get; set; }

    public string? Status { get; set; }

    public virtual TblStudentDetail? Student { get; set; }

    public virtual ICollection<TblExamQuestion> TblExamQuestions { get; set; } = new List<TblExamQuestion>();
}
