using System.Collections.ObjectModel;
using LibraryManagementSystem.Application.DTOs;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Enums;
using LibraryManagementSystem.WPF.Services;
using LibraryManagementSystem.WPF.ViewModels.Auth;
using LibraryManagementSystem.WPF.ViewModels.Base;

namespace LibraryManagementSystem.WPF.ViewModels.User;

public class UserDashboardViewModel : BaseViewModel
{
    private readonly IBookService _books;
    private readonly IRentalService _rentals;
    private readonly IAuthService _auth;
    private readonly IInventoryService _inventory;
    private readonly INavigationService _nav;

    public UserDashboardViewModel(IBookService books, IRentalService rentals, IAuthService auth,
        IInventoryService inventory, INavigationService nav)
    {
        _books = books;
        _rentals = rentals;
        _auth = auth;
        _inventory = inventory;
        _nav = nav;
    }

    public int MemberId { get; set; }
    public string MemberFullName { get; set; } = string.Empty;

    private IEnumerable<BookDto> _allBooks = [];

    private IEnumerable<BookDto> _availableBooks = [];
    public IEnumerable<BookDto> AvailableBooks
    {
        get => _availableBooks;
        set => SetProperty(ref _availableBooks, value);
    }

    private IEnumerable<RentalDto> _myRentals = [];
    public IEnumerable<RentalDto> MyRentals
    {
        get => _myRentals;
        set => SetProperty(ref _myRentals, value);
    }

    private BookDto? _selectedBook;
    public BookDto? SelectedBook
    {
        get => _selectedBook;
        set => SetProperty(ref _selectedBook, value);
    }

    private RentalDto? _selectedRental;
    public RentalDto? SelectedRental
    {
        get => _selectedRental;
        set => SetProperty(ref _selectedRental, value);
    }

    private string _searchQuery = string.Empty;
    public string SearchQuery
    {
        get => _searchQuery;
        set
        {
            SetProperty(ref _searchQuery, value);
            FilterBooks();
        }
    }

    private string _successMessage = string.Empty;
    public string SuccessMessage
    {
        get => _successMessage;
        set => SetProperty(ref _successMessage, value);
    }

    private string _activeTab = "Books";
    public string ActiveTab
    {
        get => _activeTab;
        set => SetProperty(ref _activeTab, value);
    }

    // ── Stats ─────────────────────────────────────────────────────
    private int _availableBooksCount;
    public int AvailableBooksCount
    {
        get => _availableBooksCount;
        set => SetProperty(ref _availableBooksCount, value);
    }

    private int _activeRentalCount;
    public int ActiveRentalCount
    {
        get => _activeRentalCount;
        set
        {
            SetProperty(ref _activeRentalCount, value);
            OnPropertyChanged(nameof(HasActiveRentals));
        }
    }

    public bool HasActiveRentals => ActiveRentalCount > 0;

    private decimal _outstandingDebt;
    public decimal OutstandingDebt
    {
        get => _outstandingDebt;
        set
        {
            SetProperty(ref _outstandingDebt, value);
            OnPropertyChanged(nameof(HasDebt));
        }
    }
    public bool HasDebt => OutstandingDebt > 0;

    // ── Category filter ───────────────────────────────────────────
    private ObservableCollection<string> _categories = [];
    public ObservableCollection<string> Categories
    {
        get => _categories;
        set => SetProperty(ref _categories, value);
    }

    private string? _selectedCategory;
    public string? SelectedCategory
    {
        get => _selectedCategory;
        set
        {
            SetProperty(ref _selectedCategory, value);
            FilterBooks();
        }
    }

    // ── Password change ───────────────────────────────────────────
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string NewPasswordConfirm { get; set; } = string.Empty;

    private string _passwordSuccess = string.Empty;
    public string PasswordSuccess { get => _passwordSuccess; set => SetProperty(ref _passwordSuccess, value); }

    private string _passwordError = string.Empty;
    public string PasswordError { get => _passwordError; set => SetProperty(ref _passwordError, value); }

    // ── Commands ──────────────────────────────────────────────────
    public RelayCommand SwitchToBooksCommand => new(() => ActiveTab = "Books");
    public RelayCommand SwitchToRentalsCommand => new(() => ActiveTab = "Rentals");
    public RelayCommand SwitchToPasswordCommand => new(() => ActiveTab = "Password");
    public RelayCommand LogoutCommand => new(() =>
    {
        MemberId = 0;
        MemberFullName = string.Empty;
        _nav.NavigateTo<RoleSelectionViewModel>();
    });

    public AsyncRelayCommand LoadCommand => new(LoadAsync);
    public AsyncRelayCommand RentCommand => new(RentAsync, () => SelectedBook != null);
    public AsyncRelayCommand ChangePasswordCommand => new(ChangePasswordAsync);
    public AsyncRelayCommand RequestReturnCommand => new(RequestReturnAsync,
        () => _selectedRental?.Status == RentalStatus.Active ||
              _selectedRental?.Status == RentalStatus.Overdue);

    // ── Load ──────────────────────────────────────────────────────
    private async Task LoadAsync()
    {
        IsBusy = true;
        _allBooks = await _books.GetAvailableBooksAsync();
        MyRentals = await _rentals.GetMemberRentalsAsync(MemberId);

        var cats = _allBooks.Select(b => b.CategoryName).Distinct().OrderBy(c => c).ToList();
        Categories = new ObservableCollection<string>(cats);
        IsBusy = false;

        AvailableBooksCount = _allBooks.Count();
        ActiveRentalCount = _myRentals.Count(r =>
            r.Status == RentalStatus.Active ||
            r.Status == RentalStatus.ReturnRequested ||
            r.Status == RentalStatus.Overdue);
        OutstandingDebt = _myRentals
            .Where(r => r.IsOverdue)
            .Sum(r => r.OverdueDays * r.LateFeePerDay);
        FilterBooks();
    }

    private void FilterBooks()
    {
        var result = _allBooks.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SelectedCategory))
            result = result.Where(b => b.CategoryName == SelectedCategory);

        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            var q = SearchQuery.ToLower();
            result = result.Where(b =>
                b.Title.ToLower().Contains(q) ||
                b.AuthorFullName.ToLower().Contains(q) ||
                b.CategoryName.ToLower().Contains(q) ||
                b.ISBN.Contains(q));
        }

        var list = result.ToList();
        AvailableBooks = list;
        AvailableBooksCount = list.Count;
    }

    // ── Rent ──────────────────────────────────────────────────────
    private async Task RentAsync()
    {
        if (SelectedBook == null) return;
        IsBusy = true;
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
        var (success, error) = await _rentals.RentBookAsync(MemberId, SelectedBook.Id);
        IsBusy = false;
        if (success)
        {
            SuccessMessage = $"\"{SelectedBook.Title}\" başarıyla kiralandı!";
            await LoadAsync();
        }
        else
            ErrorMessage = error;
    }

    // ── Return request ────────────────────────────────────────────
    private async Task ChangePasswordAsync()
    {
        PasswordError = string.Empty;
        PasswordSuccess = string.Empty;
        if (string.IsNullOrWhiteSpace(CurrentPassword) || string.IsNullOrWhiteSpace(NewPassword))
        { PasswordError = "Tüm alanlar gereklidir."; return; }
        if (NewPassword != NewPasswordConfirm)
        { PasswordError = "Yeni şifreler eşleşmiyor."; return; }

        IsBusy = true;
        var (success, error) = await _auth.ChangePasswordAsync(MemberId, CurrentPassword, NewPassword);
        IsBusy = false;

        if (success)
        {
            PasswordSuccess = "Şifreniz başarıyla değiştirildi.";
            CurrentPassword = string.Empty;
            NewPassword = string.Empty;
            NewPasswordConfirm = string.Empty;
        }
        else
            PasswordError = error;
    }

    private async Task RequestReturnAsync()
    {
        if (SelectedRental == null) return;
        IsBusy = true;
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
        var (success, error) = await _rentals.RequestReturnAsync(SelectedRental.Id);
        IsBusy = false;
        if (success)
        {
            SuccessMessage = "İade talebiniz alındı. Kütüphaneci onayından sonra tamamlanacak.";
            await LoadAsync();
        }
        else
            ErrorMessage = error;
    }

}
