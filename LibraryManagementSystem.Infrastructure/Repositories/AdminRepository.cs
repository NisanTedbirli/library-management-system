using LibraryManagementSystem.Application.Interfaces.Repositories;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Infrastructure.Repositories;

public class AdminRepository : BaseRepository<Admin>, IAdminRepository
{
    public AdminRepository(LibraryDbContext db) : base(db) { }

    public async Task<Admin?> GetByUsernameAsync(string username) =>
        await _db.Admins.FirstOrDefaultAsync(a => a.Username == username);
}
