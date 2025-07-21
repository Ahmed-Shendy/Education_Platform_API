using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class ParentJobConfiguration : IEntityTypeConfiguration<ParentJob>
{
    public void Configure(EntityTypeBuilder<ParentJob> builder)
    {
        builder.HasKey(pj => new { pj.ParentId, pj.Job });

        builder.HasOne(pj => pj.Parent)
            .WithMany(p => p.Jobs)
            .HasForeignKey(pj => pj.ParentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}