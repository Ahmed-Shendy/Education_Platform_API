using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class AcademicScheduleConfiguration : IEntityTypeConfiguration<AcademicSchedule>
{
    public void Configure(EntityTypeBuilder<AcademicSchedule> builder)
    {
        builder.HasKey(a => a.Id);

        builder.HasOne(a => a.Semester)
            .WithMany(s => s.AcademicSchedules)
            .HasForeignKey(a => a.SemesterId)
            .OnDelete(DeleteBehavior.Restrict);

        //builder.HasOne(a => a.StudyLevel)
        //    .WithMany(sl => sl.AcademicSchedules)
        //    .HasForeignKey(a => a.StudyLevelId)
        //    .OnDelete(DeleteBehavior.Restrict);
    }
}

public class CourseCartoon_videoConfiguration : IEntityTypeConfiguration<CourseCartoon_video>
{
    public void Configure(EntityTypeBuilder<CourseCartoon_video> builder)
    {
        builder.HasKey(a => new { a.CourseId, a.Lecture });

        builder.HasOne(a => a.Course)
            .WithMany(s => s.courseCartoon_Videos)
            .HasForeignKey(a => a.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(a => a.Cartoon_video)
            .IsRequired(true);

    }
}
