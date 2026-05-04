using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Infrastructure.Data.Configurations;

public class RentalConfiguration : IEntityTypeConfiguration<Rental>
{
    public void Configure(EntityTypeBuilder<Rental> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(r => r.LateFeePerDay).HasColumnType("decimal(10,2)");
        builder.Property(r => r.TotalLateFee).HasColumnType("decimal(10,2)");
        builder.Property(r => r.Notes).HasMaxLength(500);
        builder.Ignore(r => r.IsOverdue);
        builder.Ignore(r => r.OverdueDays);

        builder.HasOne(r => r.Member).WithMany(m => m.Rentals)
            .HasForeignKey(r => r.MemberId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(r => r.Copy).WithMany(c => c.Rentals)
            .HasForeignKey(r => r.CopyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(r => r.ProcessedByAdmin).WithMany(a => a.ProcessedRentals)
            .HasForeignKey(r => r.ProcessedByAdminId).OnDelete(DeleteBehavior.SetNull);
    }
}
