using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CoreMvcStudentExamPortalApp.Models;

public partial class CoreMvcStudentExamPortalDbContext : DbContext
{
    public CoreMvcStudentExamPortalDbContext()
    {
    }

    public CoreMvcStudentExamPortalDbContext(DbContextOptions<CoreMvcStudentExamPortalDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblContentQuestion> TblContentQuestions { get; set; }

    public virtual DbSet<TblCourse> TblCourses { get; set; }

    public virtual DbSet<TblCourseTopic> TblCourseTopics { get; set; }

    public virtual DbSet<TblExam> TblExams { get; set; }

    public virtual DbSet<TblExamQuestion> TblExamQuestions { get; set; }

    public virtual DbSet<TblQualification> TblQualifications { get; set; }

    public virtual DbSet<TblStudentDetail> TblStudentDetails { get; set; }

    public virtual DbSet<TblTopic> TblTopics { get; set; }

    public virtual DbSet<TblTopicContent> TblTopicContents { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-0U87C844;Database=CoreMvcStudentExamPortalDb;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblContentQuestion>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("PK__TblConte__0DC06FACE3255172");

            entity.Property(e => e.Option1).IsUnicode(false);
            entity.Property(e => e.Option2).IsUnicode(false);
            entity.Property(e => e.Option3).IsUnicode(false);
            entity.Property(e => e.Option4).IsUnicode(false);
            entity.Property(e => e.Question).IsUnicode(false);
            entity.Property(e => e.QuestionName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblCourse>(entity =>
        {
            entity.HasKey(e => e.CourseId).HasName("PK__TblCours__C92D71A78051217F");

            entity.Property(e => e.CourseName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblCourseTopic>(entity =>
        {
            entity.HasKey(e => e.CourseTopicId).HasName("PK__TblCours__0E466DF3834C36B1");

            entity.Property(e => e.CourseTopicName)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Topic).WithMany(p => p.TblCourseTopics)
                .HasForeignKey(d => d.TopicId)
                .HasConstraintName("fktpid");
        });

        modelBuilder.Entity<TblExam>(entity =>
        {
            entity.HasKey(e => e.ExamId).HasName("PK__TblExams__297521C7CF573898");

            entity.Property(e => e.ExamEndTime).HasColumnType("datetime");
            entity.Property(e => e.ExamStartTime).HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Student).WithMany(p => p.TblExams)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("sid");
        });

        modelBuilder.Entity<TblExamQuestion>(entity =>
        {
            entity.HasKey(e => e.ExamQuestionId).HasName("PK__TblExamQ__EFAED8466456A38A");

            entity.HasOne(d => d.Exam).WithMany(p => p.TblExamQuestions)
                .HasForeignKey(d => d.ExamId)
                .HasConstraintName("eid");

            entity.HasOne(d => d.Question).WithMany(p => p.TblExamQuestions)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("qnid");
        });

        modelBuilder.Entity<TblQualification>(entity =>
        {
            entity.HasKey(e => e.QualificationId).HasName("PK__TblQuali__C95C12AA69DF50EF");

            entity.Property(e => e.QualificationName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblStudentDetail>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__TblStude__32C52B99A3AB9C7F");

            entity.HasIndex(e => e.EmailAddress, "UQ__TblStude__49A14740A9CD66AE").IsUnique();

            entity.Property(e => e.EmailAddress)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Gender)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Photo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.StudentName)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Qualification).WithMany(p => p.TblStudentDetails)
                .HasForeignKey(d => d.QualificationId)
                .HasConstraintName("qid");
        });

        modelBuilder.Entity<TblTopic>(entity =>
        {
            entity.HasKey(e => e.TopicId).HasName("PK__TblTopic__022E0F5D6AF5FCD9");

            entity.Property(e => e.TopicName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblTopicContent>(entity =>
        {
            entity.HasKey(e => e.ContentId).HasName("PK__TblTopic__2907A81EDEF9B108");

            entity.Property(e => e.ContentName)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Topic).WithMany(p => p.TblTopicContents)
                .HasForeignKey(d => d.TopicId)
                .HasConstraintName("fktid");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
