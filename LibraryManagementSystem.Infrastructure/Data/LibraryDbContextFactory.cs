using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LibraryManagementSystem.Infrastructure.Data;

public class LibraryDbContextFactory : IDesignTimeDbContextFactory<LibraryDbContext>
{
    public LibraryDbContext CreateDbContext(string[] args)
    {
        var opts = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseSqlite("Data Source=library.db")
            .Options;
        return new LibraryDbContext(opts);
    }
}
