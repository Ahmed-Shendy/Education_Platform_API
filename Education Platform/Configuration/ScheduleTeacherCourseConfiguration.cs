using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class ScheduleTeacherCourseConfiguration : IEntityTypeConfiguration<ScheduleTeacherCourse>
{
    public void Configure(EntityTypeBuilder<ScheduleTeacherCourse> builder)
    {
        builder.HasKey(stc => stc.Id);

        builder.HasOne(stc => stc.scheduleDayes)
            .WithMany(sd => sd.ScheduleTeacherCourses)
            .HasForeignKey(stc => stc.ScheduleDayesId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(stc => stc.Teacher)
            .WithMany(t => t.ScheduleTeacherCourses)
            .HasForeignKey(stc => stc.TeacherId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(stc => stc.Course)
            .WithMany(c => c.ScheduleTeacherCourses)
            .HasForeignKey(stc => stc.CourseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

