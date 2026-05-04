using LibraryManagementSystem.Application.Interfaces.Repositories;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Infrastructure.Repositories;

public class MemberRepository : BaseRepository<Member>, IMemberRepository
{
    public MemberRepository(LibraryDbContext db) : base(db) { }

    public async Task<Member?> GetByEmailAsync(string email) =>
        await _db.Members.FirstOrDefaultAsync(m => m.Email == email);

    public async Task<IEnumerable<Member>> GetAllWithRentalsAsync() =>
        await _db.Members
            .Include(m => m.Rentals)
                .ThenInclude(r => r.Copy)
                    .ThenInclude(c => c.Book)
            .ToListAsync();

    public async Task ToggleActiveAsync(int memberId)
    {
        await _db.Members
            .Where(m => m.Id == memberId)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.IsActive, m => !m.IsActive));
    }
}
