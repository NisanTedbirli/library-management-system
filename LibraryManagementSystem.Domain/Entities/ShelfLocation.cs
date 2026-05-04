namespace LibraryManagementSystem.Domain.Entities;

public class ShelfLocation : BaseEntity
{
    public string AisleCode { get; set; } = string.Empty;
    public int ShelfNumber { get; set; }
    public string PositionLabel => $"{AisleCode}-{ShelfNumber}";

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
