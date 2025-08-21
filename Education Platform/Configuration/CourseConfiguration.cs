using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.HasKey(c => c.Id);

        builder.HasOne(c => c.Stage)
            .WithMany(s => s.Courses)
            .HasForeignKey(c => c.StageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.Semester)
            .WithMany(s => s.Courses)
            .HasForeignKey(c => c.SemesterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.StudyLevel)
            .WithMany(sl => sl.Courses)
            .HasForeignKey(c => c.StudyLevelId)
            .OnDelete(DeleteBehavior.Restrict);


        //builder.HasOne(c => c.Plan)
        //    .WithMany(sl => sl.Courses)
        //    .HasForeignKey(c => c.PlanId)
        //    .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.AcademicYear)
           .WithMany(s => s.courses)
           .HasForeignKey(c => c.AcademicYearId)
           .OnDelete(DeleteBehavior.Restrict);
    }
}
