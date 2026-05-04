using LibraryManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Infrastructure.Data.Configurations;

public class ShelfLocationConfiguration : IEntityTypeConfiguration<ShelfLocation>
{
    public void Configure(EntityTypeBuilder<ShelfLocation> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.AisleCode).HasMaxLength(10).IsRequired();
        builder.HasIndex(s => new { s.AisleCode, s.ShelfNumber }).IsUnique();
        builder.Ignore(s => s.PositionLabel);
    }
}
