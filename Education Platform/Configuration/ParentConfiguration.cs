using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class ParentConfiguration : IEntityTypeConfiguration<Parent>
{
    public void Configure(EntityTypeBuilder<Parent> builder)
    {
        builder.HasKey(p => p.Id);

        builder.HasMany(p => p.Students)
            .WithOne(s => s.Parent)
            .HasForeignKey(s => s.ParentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.StudentApplies)
            .WithOne(s => s.Parent)
            .HasForeignKey(s => s.ParentId)
            .OnDelete(DeleteBehavior.Cascade);


    }
}

public class Job_DiscountConfiguration : IEntityTypeConfiguration<Job_Discount>
{
    public void Configure(EntityTypeBuilder<Job_Discount> builder)
    {
        builder.HasKey(j => j.Id);

        builder.HasMany(j => j.Parents)
            .WithOne(s => s.Job_Discount)
            .HasForeignKey(s => s.Job_DiscountId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}