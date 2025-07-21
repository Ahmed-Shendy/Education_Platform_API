using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class TeacherPhoneConfiguration : IEntityTypeConfiguration<TeacherPhone>
{
    public void Configure(EntityTypeBuilder<TeacherPhone> builder)
    {
        builder.HasKey(tp => new { tp.TeacherId, tp.PhoneNumber });

        builder.HasOne(tp => tp.Teacher)
            .WithMany(t => t.TeacherPhones)
            .HasForeignKey(tp => tp.TeacherId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
