using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class SemesterConfiguration : IEntityTypeConfiguration<Semester>
{
    public void Configure(EntityTypeBuilder<Semester> builder)
    {
        builder.HasKey(s => s.Id);

        //builder.HasOne(s => s.AcademicYear)
        //    .WithMany(a => a.academicYearSemesters)
        //    .HasForeignKey(s => s.AcademicYearId)
        //    .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
       new Semester { Id = 1, Name = "Semester 1" },
            new Semester { Id = 2, Name = "Semester 2" }
        );
    }
}
