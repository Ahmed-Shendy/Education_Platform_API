using Education_Platform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class AdminRolesConfiguration : IEntityTypeConfiguration<AdminRoles>
{
    public void Configure(EntityTypeBuilder<AdminRoles> builder)
    {
        builder.HasKey(c => new { c.AdminId , c.RoleId });

    }
}
