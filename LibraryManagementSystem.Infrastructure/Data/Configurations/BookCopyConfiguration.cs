using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Infrastructure.Data.Configurations;

public class BookCopyConfiguration : IEntityTypeConfiguration<BookCopy>
{
    public void Configure(EntityTypeBuilder<BookCopy> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Condition).HasConversion<string>().HasMaxLength(20);
        builder.Property(c => c.Notes).HasMaxLength(500);
        builder.HasIndex(c => new { c.BookId, c.CopyNumber }).IsUnique();

        builder.HasOne(c => c.Book).WithMany(b => b.Copies)
            .HasForeignKey(c => c.BookId).OnDelete(DeleteBehavior.Cascade);
    }
}
