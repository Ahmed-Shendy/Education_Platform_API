using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class CoursesPlanConfiguration : IEntityTypeConfiguration<CoursesPlan>
{
    public void Configure(EntityTypeBuilder<CoursesPlan> builder)
    {
        builder.HasKey(a => new { a.CourseId, a.PlanId });

        builder.HasOne(a => a.Course)
            .WithMany(c => c.CoursesPlans)
            .HasForeignKey(a => a.CourseId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(a => a.Plan)
            .WithMany(p => p.CoursesPlans)
            .HasForeignKey(a => a.PlanId)
            .OnDelete(DeleteBehavior.Cascade);
            

    }
}
