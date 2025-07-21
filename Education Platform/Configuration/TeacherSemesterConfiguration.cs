using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class TeacherSemesterConfiguration : IEntityTypeConfiguration<TeacherSemester>
{
    public void Configure(EntityTypeBuilder<TeacherSemester> builder)
    {
        builder.HasKey(ts => new { ts.TeacherId, ts.SemesterId });

        builder.HasOne(ts => ts.Teacher)
            .WithMany(t => t.TeacherSemesters)
            .HasForeignKey(ts => ts.TeacherId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ts => ts.Semester)
            .WithMany(s => s.TeacherSemesters)
            .HasForeignKey(ts => ts.SemesterId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

