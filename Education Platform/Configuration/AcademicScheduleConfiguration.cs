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


public class ErrorLogConfiguration : IEntityTypeConfiguration<ErrorLog>
{
    public void Configure(EntityTypeBuilder<ErrorLog> builder)
    {
        builder.Property(e => e.Message).IsRequired();
        builder.Property(e => e.Source).IsRequired();
        builder.Property(e => e.ExceptionType);
        builder.Property(e => e.RequestPath);
        builder.Property(e => e.RequestMethod);
        builder.Property(e => e.UserEmail);
        builder.Property(e => e.UserIp);
        builder.HasIndex(e => e.OccurredAt);
        builder.HasIndex(e => e.StatusCode);
        builder.HasIndex(e => e.ExceptionType);

    }
}
