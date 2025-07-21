using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class TeacherExamConfiguration : IEntityTypeConfiguration<TeacherExam>
{
    public void Configure(EntityTypeBuilder<TeacherExam> builder)
    {
        builder.HasKey(te => new { te.TeacherId, te.ExamId });

        builder.HasOne(te => te.Teacher)
            .WithMany(t => t.TeacherExams)
            .HasForeignKey(te => te.TeacherId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(te => te.Exam)
            .WithMany(e => e.TeacherExams)
            .HasForeignKey(te => te.ExamId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

