using LibraryManagementSystem.Domain.Entities;

namespace LibraryManagementSystem.Application.Interfaces.Repositories;

public interface IAuthorRepository : IRepository<Author>
{
    Task<Author?> FindByNameAsync(string firstName, string lastName);
}
