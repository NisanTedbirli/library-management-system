using LibraryManagementSystem.Application.Interfaces.Repositories;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.Data;

namespace LibraryManagementSystem.Infrastructure.Repositories;

public class ShelfLocationRepository : BaseRepository<ShelfLocation>, IShelfLocationRepository
{
    public ShelfLocationRepository(LibraryDbContext db) : base(db) { }
}
