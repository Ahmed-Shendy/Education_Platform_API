using Education_Platform.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Education_Platform.Configuration;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasOne(u => u.Student)
            .WithOne(s => s.User)
            .HasForeignKey<Student>(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(u => u.Teacher)
            .WithOne(t => t.User)
            .HasForeignKey<Teacher>(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(u => u.Parent)
            .WithOne(p => p.User)
            .HasForeignKey<Parent>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(u => u.Admin)
            .WithOne(a => a.User)
            .HasForeignKey<Admin>(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
           .OwnsMany(x => x.RefreshTokens)
           .ToTable("RefreshTokens")
           .WithOwner()
           .HasForeignKey("UserId");

        // set default value for all users 
        builder.Property(u => u.TryCounter)
       .HasDefaultValue((short)0);

    }
}

public static class DefaultUsers
{

    public const string AdminId = "6dc6528a-b280-4770-9eae-82671ee81ef7";
    public const string AdminEmail = "PlatformAdmin987@gmail.com";
    public const string AdminUserName = "PlatformAdmin987@gmail.com";
    public const string AdminPassword = "P@ssword123";
    public const string AdminPasswordhash = "AQAAAAIAAYagAAAAEJfGdvWBeHvfAyjwn6J4BsXDTD/dtojncyQuBZuGC2sb7vQdxC/avd4PLLby6KOZzA==";
    public const string AdminSecurityStamp = "55BF92C9EF0249CDA210D85D1A851BC9";
    public const string AdminConcurrencyStamp = "99d2bbc6-bc54-4248-a172-a77de3ae4430";
    public static readonly DateOnly AdminBirthDate = new DateOnly(1990, 1, 1);
}
