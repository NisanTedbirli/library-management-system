namespace LibraryManagementSystem.Domain.Entities;

public class Author : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
