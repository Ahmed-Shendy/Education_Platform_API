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

