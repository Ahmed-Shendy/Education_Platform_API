using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.HasKey(s => s.Id);

        builder.HasOne(s => s.Parent)
            .WithMany(p => p.Students)
            .HasForeignKey(s => s.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Plan)
            .WithMany(p => p.Students)
            .HasForeignKey(s => s.PlanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.AcademicYear)
            .WithMany(a => a.Students)
            .HasForeignKey(s => s.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.StudyLevel)
            .WithMany(sl => sl.Students)
            .HasForeignKey(s => s.StudyLevelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Semester)
            .WithMany(s => s.Students)
            .HasForeignKey(s => s.SemesterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Stage)
            .WithMany(s => s.Students)
            .HasForeignKey(s => s.StageId)
            .OnDelete(DeleteBehavior.Restrict);

         builder.Property(s => s.IsPayed)
        .HasDefaultValue(false);

        builder.Property(s => s.IsDisabled)
       .HasDefaultValue(false);
    }
}
