using System;
using System.Collections.Generic;

namespace CoreMvcStudentExamPortalApp.Models;

public partial class TblStudentDetail
{
    public int StudentId { get; set; }

    public string? StudentName { get; set; }

    public int? QualificationId { get; set; }

    public string? Gender { get; set; }

    public DateOnly? BirthDate { get; set; }

    public string EmailAddress { get; set; } = null!;

    public string? Photo { get; set; }

    public string? Password { get; set; }

    public virtual TblQualification? Qualification { get; set; }

    public virtual ICollection<TblExam> TblExams { get; set; } = new List<TblExam>();
}
