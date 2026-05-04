using LibraryManagementSystem.Application.Interfaces.Repositories;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Infrastructure.Repositories;

public class AuthorRepository : BaseRepository<Author>, IAuthorRepository
{
    public AuthorRepository(LibraryDbContext db) : base(db) { }

    public async Task<Author?> FindByNameAsync(string firstName, string lastName) =>
        await _db.Authors.FirstOrDefaultAsync(a =>
            a.FirstName.ToLower() == firstName.ToLower() &&
            a.LastName.ToLower() == lastName.ToLower());
}
