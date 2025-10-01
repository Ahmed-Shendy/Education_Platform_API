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
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.StudyLevel)
            .WithMany(sl => sl.AcademicSchedules)
            .HasForeignKey(a => a.StudyLevelId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.AcademicYear)
            .WithMany(ay => ay.AcademicSchedules)
            .HasForeignKey(a => a.AcademicYearId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(a => a.scheduleDayes)
            .WithOne(sd => sd.AcademicSchedule)
            .HasForeignKey(sd => sd.AcademicScheduleId)
            .OnDelete(DeleteBehavior.Cascade);

    }
}

public class StudentApplyCourseConfiguration : IEntityTypeConfiguration<StudentApplyCourse>
{
    public void Configure(EntityTypeBuilder<StudentApplyCourse> builder)
    {
        builder.HasKey(a => new { a.StudentApplyId, a.CourseId });

        builder.HasOne(a => a.StudentApply)
            .WithMany(sa => sa.Courses)
            .HasForeignKey(a => a.StudentApplyId)
            .OnDelete(DeleteBehavior.Cascade);

       

    }
}