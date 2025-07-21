using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class StudyLevelConfiguration : IEntityTypeConfiguration<StudyLevel>
{
    public void Configure(EntityTypeBuilder<StudyLevel> builder)
    {
        builder.HasKey(sl => sl.Id);
    }
}
