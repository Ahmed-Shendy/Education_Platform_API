using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class ErrorLogConfiguration : IEntityTypeConfiguration<ErrorLog>
{
    public void Configure(EntityTypeBuilder<ErrorLog> builder)
    {
        builder.Property(e => e.Message).IsRequired();
        builder.Property(e => e.Source).IsRequired();
        builder.Property(e => e.ExceptionType);
        builder.Property(e => e.RequestPath);
        builder.Property(e => e.RequestMethod);
        builder.Property(e => e.UserEmail);
        builder.Property(e => e.UserIp);
        builder.HasIndex(e => e.OccurredAt);
        builder.HasIndex(e => e.StatusCode);
        builder.HasIndex(e => e.ExceptionType);

    }
}
