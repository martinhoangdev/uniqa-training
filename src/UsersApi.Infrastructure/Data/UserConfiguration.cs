using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UsersApi.Core.Users;

namespace UsersApi.Infrastructure.Data;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public const int EmailMaxLength = 254;
    public const int NameMaxLength = 100;

    /// <summary>E.164 has at most 15 digits, the rest is room for a plus sign and formatting.</summary>
    public const int PhoneNumberMaxLength = 30;

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Email).HasMaxLength(EmailMaxLength).IsRequired();
        builder.HasIndex(u => u.Email).IsUnique();
        builder.Property(u => u.Name).HasMaxLength(NameMaxLength).IsRequired();
        builder.Property(u => u.PhoneNumber).HasMaxLength(PhoneNumberMaxLength);
        builder.Property(u => u.Role).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(u => u.CreatedAt).IsRequired();
    }
}
