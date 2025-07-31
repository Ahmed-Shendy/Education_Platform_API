using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class TeaherAndSchoolClassesConfiguration : IEntityTypeConfiguration<TeaherAndSchoolClasses>
{
    public void Configure(EntityTypeBuilder<TeaherAndSchoolClasses> builder)
    {
        builder.HasKey(cd => new {cd.TeacherId, cd.School_ClassId });

        builder.HasOne(cd => cd.Teacher)
            .WithMany(c => c.teaherAndSchoolClasses)
            .HasForeignKey(cd => cd.TeacherId)
            .OnDelete(DeleteBehavior.Cascade);


        builder.HasOne(cd => cd.School_Class)
            .WithMany(sc => sc.teaherAndSchoolClasses)
            .HasForeignKey(cd => cd.School_ClassId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}