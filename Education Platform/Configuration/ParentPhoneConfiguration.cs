using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class ParentPhoneConfiguration : IEntityTypeConfiguration<ParentPhone>
{
    public void Configure(EntityTypeBuilder<ParentPhone> builder)
    {
        builder.HasKey(pp => new { pp.ParentId, pp.Phone });

        builder.HasOne(pp => pp.Parent)
            .WithMany(p => p.Phones)
            .HasForeignKey(pp => pp.ParentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}