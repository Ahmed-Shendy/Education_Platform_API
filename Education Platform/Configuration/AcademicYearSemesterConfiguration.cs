using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class AcademicYearSemesterConfiguration : IEntityTypeConfiguration<AcademicYearSemester>
{
    public void Configure(EntityTypeBuilder<AcademicYearSemester> builder)
    {
        builder.HasKey(a => new { a.academicYearId , a.SemesterId });

        builder.HasOne(a => a.Semester)
            .WithMany(s => s.academicYearSemesters)
            .HasForeignKey(a => a.SemesterId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.academicYear)
            .WithMany(s => s.academicYearSemesters)
            .HasForeignKey(a => a.academicYearId)
            .OnDelete(DeleteBehavior.Cascade);


    }
}
