using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class StudentExamConfiguration : IEntityTypeConfiguration<StudentExam>
{
    public void Configure(EntityTypeBuilder<StudentExam> builder)
    {
        builder.HasKey(se => new { se.StudentId, se.ExamId });

        builder.HasOne(se => se.Student)
            .WithMany(s => s.studentExams)
            .HasForeignKey(se => se.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(se => se.Exam)
            .WithMany(e => e.StudentExams)
            .HasForeignKey(se => se.ExamId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

