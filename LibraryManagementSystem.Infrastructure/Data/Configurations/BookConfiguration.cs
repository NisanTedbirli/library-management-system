using LibraryManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Infrastructure.Data.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Title).HasMaxLength(300).IsRequired();
        builder.Property(b => b.ISBN).HasMaxLength(20).IsRequired();
        builder.HasIndex(b => b.ISBN).IsUnique();
        builder.Property(b => b.Publisher).HasMaxLength(200);
        builder.Property(b => b.Description).HasMaxLength(2000);

        builder.HasOne(b => b.Author).WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(b => b.Category).WithMany(c => c.Books)
            .HasForeignKey(b => b.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(b => b.ShelfLocation).WithMany(s => s.Books)
            .HasForeignKey(b => b.ShelfLocationId).OnDelete(DeleteBehavior.SetNull);
    }
}
