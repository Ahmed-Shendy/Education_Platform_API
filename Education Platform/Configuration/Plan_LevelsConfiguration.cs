using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class Plan_LevelsConfiguration : IEntityTypeConfiguration<Plans_Levels>
{
    public void Configure(EntityTypeBuilder<Plans_Levels> builder)
    {
        builder.HasKey(sl => new { sl.PlanId, sl.StudylevelId });

        builder.HasOne(sl => sl.Plan)
            .WithMany(s => s.Plans_Levels)
            .HasForeignKey(sl => sl.PlanId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(sl => sl.StudyLevel)
            .WithMany(sl => sl.Plans_Levels)
            .HasForeignKey(sl => sl.StudylevelId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
