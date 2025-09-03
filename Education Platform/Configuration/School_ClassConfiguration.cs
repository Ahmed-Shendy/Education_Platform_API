using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class School_ClassConfiguration : IEntityTypeConfiguration<School_Class>
{
    public void Configure(EntityTypeBuilder<School_Class> builder)
    {
      
        builder.Property(b => b.CurrentStudent)
            .HasDefaultValue(0);

        //builder.HasOne(pp => pp.Parent)
        //    .WithMany(p => p.Phones)
        //    .HasForeignKey(pp => pp.ParentId)
        //    .OnDelete(DeleteBehavior.Cascade);
    }
}
