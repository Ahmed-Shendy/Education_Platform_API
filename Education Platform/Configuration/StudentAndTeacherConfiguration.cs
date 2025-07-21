using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class StudentAndTeacherConfiguration : IEntityTypeConfiguration<StudentAndTeacher>
{
    public void Configure(EntityTypeBuilder<StudentAndTeacher> builder)
    {
        builder.HasKey(st => new { st.StudentId, st.TeacherId });

        builder.HasOne(st => st.Student)
            .WithMany(s => s.StudentTeachers)
            .HasForeignKey(st => st.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(st => st.Teacher)
            .WithMany(t => t.StudentTeachers)
            .HasForeignKey(st => st.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

