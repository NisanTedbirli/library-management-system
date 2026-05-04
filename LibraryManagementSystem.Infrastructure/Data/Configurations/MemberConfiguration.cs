using LibraryManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Infrastructure.Data.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.HasKey(m => m.Id);
        builder.Property(m => m.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(m => m.LastName).HasMaxLength(100).IsRequired();
        builder.Property(m => m.Email).HasMaxLength(200).IsRequired();
        builder.HasIndex(m => m.Email).IsUnique();
        builder.Property(m => m.PasswordHash).HasMaxLength(256).IsRequired();
        builder.Property(m => m.PhoneNumber).HasMaxLength(20);
        builder.Ignore(m => m.FullName);
    }
}
