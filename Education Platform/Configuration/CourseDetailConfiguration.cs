using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class CourseDetailConfiguration : IEntityTypeConfiguration<CourseDetail>
{
    public void Configure(EntityTypeBuilder<CourseDetail> builder)
    {
        builder.HasKey(cd => new { cd.CourseId, cd.Lecture , cd.School_ClassId });

        builder.HasOne(cd => cd.Course)
            .WithMany(c => c.CourseDetails)
            .HasForeignKey(cd => cd.CourseId)
            .OnDelete(DeleteBehavior.Cascade);


        builder.HasOne(cd => cd.School_Class)
            .WithMany(sc => sc.courseDetails)
            .HasForeignKey(cd => cd.School_ClassId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
