using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.HasKey(t => t.Id);

        builder.HasOne(t => t.Stage)
            .WithMany(s => s.Teachers)
            .HasForeignKey(t => t.StageId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
