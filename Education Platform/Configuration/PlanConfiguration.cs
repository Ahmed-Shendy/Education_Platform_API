using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

//=============


public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.HasKey(p => p.Id);

        builder.HasData(
            new Plan
            {
                Id = 1,
                Name = "Ofline Plan",
                Description = "Description",
            },
            new Plan
            {
                Id = 2,
                Name = "Online Plan",
                Description = "Description",
            },
            new Plan
            {
                Id = 3,
                Name = "Online Courses",
                Description = "Description",
            });
    }
}
