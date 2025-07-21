using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class TeacherStudyLevelConfiguration : IEntityTypeConfiguration<TeacherStudyLevel>
{
    public void Configure(EntityTypeBuilder<TeacherStudyLevel> builder)
    {
        builder.HasKey(tsl => new { tsl.TeacherId, tsl.StudyLevelId });

        builder.HasOne(tsl => tsl.Teacher)
            .WithMany(t => t.TeacherStudyLevels)
            .HasForeignKey(tsl => tsl.TeacherId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(tsl => tsl.StudyLevel)
            .WithMany(sl => sl.TeacherStudyLevels)
            .HasForeignKey(tsl => tsl.StudyLevelId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

