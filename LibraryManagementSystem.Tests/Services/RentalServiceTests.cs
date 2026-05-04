using FluentAssertions;
using LibraryManagementSystem.Application.Interfaces.Repositories;
using LibraryManagementSystem.Application.Services;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Enums;
using Moq;

namespace LibraryManagementSystem.Tests.Services;

public class RentalServiceTests
{
    private readonly Mock<IRentalRepository> _rentals = new();
    private readonly Mock<IBookRepository> _books = new();
    private readonly Mock<IBookCopyRepository> _copies = new();
    private readonly Mock<IMemberRepository> _members = new();

    private RentalService CreateService() =>
        new(_rentals.Object, _books.Object, _copies.Object, _members.Object);

    private void SetupHappyPath(int memberId = 1, int bookId = 1)
    {
        _rentals.Setup(r => r.GetActiveRentalCountForMemberAsync(memberId)).ReturnsAsync(0);
        _rentals.Setup(r => r.GetOutstandingLateFeeForMemberAsync(memberId)).ReturnsAsync(0m);

        var copy = new BookCopy { Id = 1, BookId = bookId, CopyNumber = 1, IsAvailable = true };
        _copies.Setup(c => c.GetAvailableCopyAsync(bookId)).ReturnsAsync(copy);

        var book = new Book { Id = bookId, Title = "Test Kitap", PageCount = 200 };
        _books.Setup(b => b.GetByIdAsync(bookId)).ReturnsAsync(book);
    }

    [Fact]
    public async Task RentBook_HappyPath_CreatesRentalAndMarksCopyUnavailable()
    {
        SetupHappyPath();
        var svc = CreateService();

        var (success, error) = await svc.RentBookAsync(1, 1);

        success.Should().BeTrue();
        error.Should().BeEmpty();
        _rentals.Verify(r => r.AddAsync(It.IsAny<Rental>()), Times.Once);
        _copies.Verify(c => c.UpdateAsync(It.Is<BookCopy>(bc => !bc.IsAvailable)), Times.Once);
    }

    [Fact]
    public async Task RentBook_WhenMemberHas3ActiveRentals_ReturnsError()
    {
        _rentals.Setup(r => r.GetActiveRentalCountForMemberAsync(1)).ReturnsAsync(3);
        var svc = CreateService();

        var (success, error) = await svc.RentBookAsync(1, 1);

        success.Should().BeFalse();
        error.Should().Contain("3");
        _rentals.Verify(r => r.AddAsync(It.IsAny<Rental>()), Times.Never);
    }

    [Fact]
    public async Task RentBook_WhenDebtExceeds50TRY_ReturnsError()
    {
        _rentals.Setup(r => r.GetActiveRentalCountForMemberAsync(1)).ReturnsAsync(0);
        _rentals.Setup(r => r.GetOutstandingLateFeeForMemberAsync(1)).ReturnsAsync(60m);
        var svc = CreateService();

        var (success, error) = await svc.RentBookAsync(1, 1);

        success.Should().BeFalse();
        error.Should().Contain("60");
        _rentals.Verify(r => r.AddAsync(It.IsAny<Rental>()), Times.Never);
    }

    [Fact]
    public async Task RentBook_WhenNoCopyAvailable_ReturnsError()
    {
        _rentals.Setup(r => r.GetActiveRentalCountForMemberAsync(1)).ReturnsAsync(0);
        _rentals.Setup(r => r.GetOutstandingLateFeeForMemberAsync(1)).ReturnsAsync(0m);
        _copies.Setup(c => c.GetAvailableCopyAsync(1)).ReturnsAsync((BookCopy?)null);
        var svc = CreateService();

        var (success, error) = await svc.RentBookAsync(1, 1);

        success.Should().BeFalse();
        error.Should().Contain("müsait");
    }

    [Fact]
    public async Task MarkOverdue_CallsRepositoryMethod()
    {
        _rentals.Setup(r => r.MarkOverdueAsync()).Returns(Task.CompletedTask);
        var svc = CreateService();

        await svc.MarkOverdueRentalsAsync();

        _rentals.Verify(r => r.MarkOverdueAsync(), Times.Once);
    }

    [Fact]
    public async Task ReturnBook_WithLateFee_CalculatesCorrectly()
    {
        var dueDate = DateTime.UtcNow.Date.AddDays(-3);
        var rental = new Rental
        {
            Id = 1,
            CopyId = 1,
            Status = RentalStatus.Active,
            DueDate = dueDate,
            LateFeePerDay = 1.00m
        };
        _rentals.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(rental);
        _copies.Setup(c => c.GetByIdAsync(1)).ReturnsAsync(new BookCopy { Id = 1, IsAvailable = false });
        var svc = CreateService();

        var (success, lateFee) = await svc.ReturnBookAsync(1, 1);

        success.Should().BeTrue();
        lateFee.Should().Be(3m);
        rental.Status.Should().Be(RentalStatus.Returned);
        _rentals.Verify(r => r.UpdateAsync(It.IsAny<Rental>()), Times.Once);
    }
}
