using FluentAssertions;
using LibraryManagementSystem.Application.Interfaces.Repositories;
using LibraryManagementSystem.Application.Services;
using LibraryManagementSystem.Domain.Entities;
using Moq;

namespace LibraryManagementSystem.Tests.Services;

public class InventoryServiceTests
{
    private readonly Mock<IBookRepository> _books = new();
    private readonly Mock<IBookCopyRepository> _copies = new();
    private readonly Mock<IShelfLocationRepository> _shelves = new();
    private readonly Mock<ICategoryRepository> _categories = new();
    private readonly Mock<IAuthorRepository> _authors = new();
    private readonly Mock<IMemberRepository> _members = new();

    private InventoryService CreateService() =>
        new(_books.Object, _copies.Object, _shelves.Object,
            _categories.Object, _authors.Object, _members.Object);

    [Fact]
    public async Task AddBook_WithValidData_CreatesBookAndCopies()
    {
        var capturedBook = (Book?)null;
        _books.Setup(b => b.AddAsync(It.IsAny<Book>()))
            .Callback<Book>(b => { b.Id = 42; capturedBook = b; })
            .Returns(Task.CompletedTask);
        _copies.Setup(c => c.AddAsync(It.IsAny<BookCopy>())).Returns(Task.CompletedTask);
        var svc = CreateService();

        var (success, error) = await svc.AddBookWithCopiesAsync(
            "Test Kitap", "1234567890", 200, "YKY", 2024, 1, 1, null, 3);

        success.Should().BeTrue();
        error.Should().BeEmpty();
        capturedBook!.Title.Should().Be("Test Kitap");
        capturedBook.IsAvailableForRental.Should().BeTrue();
        _copies.Verify(c => c.AddAsync(It.IsAny<BookCopy>()), Times.Exactly(3));
    }

    [Fact]
    public async Task AddBook_WithEmptyTitle_ReturnsError()
    {
        var svc = CreateService();

        var (success, error) = await svc.AddBookWithCopiesAsync(
            "", "isbn", 100, null, null, 1, 1, null, 1);

        success.Should().BeFalse();
        error.Should().Contain("gerekli");
        _books.Verify(b => b.AddAsync(It.IsAny<Book>()), Times.Never);
    }

    [Fact]
    public async Task DeleteBook_SoftDeletesBook()
    {
        var book = new Book { Id = 1, Title = "Silinecek" };
        _books.Setup(b => b.GetByIdAsync(1)).ReturnsAsync(book);
        _books.Setup(b => b.DeleteAsync(1)).Returns(Task.CompletedTask);
        var svc = CreateService();

        var (success, error) = await svc.DeleteBookAsync(1);

        success.Should().BeTrue();
        _books.Verify(b => b.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task Toggle_FlipsRentalAvailability()
    {
        var book = new Book { Id = 1, Title = "Kitap", IsAvailableForRental = true };
        _books.Setup(b => b.GetByIdAsync(1)).ReturnsAsync(book);
        _books.Setup(b => b.UpdateAsync(It.IsAny<Book>())).Returns(Task.CompletedTask);
        var svc = CreateService();

        var (success, isNowAvailable) = await svc.ToggleRentalAvailabilityAsync(1);

        success.Should().BeTrue();
        isNowAvailable.Should().BeFalse();
        _books.Verify(b => b.UpdateAsync(It.Is<Book>(b => !b.IsAvailableForRental)), Times.Once);
    }
}
