using LibraryManagementSystem.Domain.Entities;

namespace LibraryManagementSystem.Application.Interfaces.Repositories;

public interface IMemberRepository : IRepository<Member>
{
    Task<Member?> GetByEmailAsync(string email);
    Task<IEnumerable<Member>> GetAllWithRentalsAsync();
    Task ToggleActiveAsync(int memberId);
}
