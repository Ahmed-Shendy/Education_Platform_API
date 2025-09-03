using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class ScheduleTimeConfiguration : IEntityTypeConfiguration<ScheduleTime>
{
    public void Configure(EntityTypeBuilder<ScheduleTime> builder)
    {
        builder.HasKey(a => a.Id);


        builder.HasMany(a => a.academicSchedules)
            .WithOne(sd => sd.scheduleTime)
            .HasForeignKey(sd => sd.ScheduleTimeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(a => a.students)
          .WithOne(sd => sd.scheduleTime)
          .HasForeignKey(sd => sd.ScheduleTimeId)
          .OnDelete(DeleteBehavior.SetNull);

        builder.Property(a => a.Name).IsRequired().HasMaxLength(100);

        // set 2 rows as data Morning , Evening
        builder.HasData(
            new ScheduleTime { Id = 1, Name = "صباحي" },
            new ScheduleTime { Id = 2, Name = "مسائي" }
        );


    }
}
