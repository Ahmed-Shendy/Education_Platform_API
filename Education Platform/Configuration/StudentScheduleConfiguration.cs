using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class StudentScheduleConfiguration : IEntityTypeConfiguration<StudentSchedule>
{
    public void Configure(EntityTypeBuilder<StudentSchedule> builder)
    {
        builder.HasKey(ss => new { ss.StudentId, ss.ScheduleId });

        builder.HasOne(ss => ss.Student)
            .WithMany(s => s.studentSchedules)
            .HasForeignKey(ss => ss.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ss => ss.Schedule)
            .WithMany(s => s.StudentSchedules)
            .HasForeignKey(ss => ss.ScheduleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

