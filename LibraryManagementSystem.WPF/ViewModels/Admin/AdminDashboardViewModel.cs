using System.Collections.ObjectModel;
using LibraryManagementSystem.Application.DTOs;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.WPF.Services;
using LibraryManagementSystem.WPF.ViewModels.Auth;
using LibraryManagementSystem.WPF.ViewModels.Base;

namespace LibraryManagementSystem.WPF.ViewModels.Admin;

public class AdminDashboardViewModel : BaseViewModel
{
    private readonly IRentalService _rentals;
    private readonly IInventoryService _inventory;
    private readonly INavigationService _nav;
    private readonly IDialogService _dialog;

    public AdminDashboardViewModel(IRentalService rentals, IInventoryService inventory,
        INavigationService nav, IDialogService dialog)
    {
        _rentals = rentals;
        _inventory = inventory;
        _nav = nav;
        _dialog = dialog;
    }

    public int AdminId { get; set; }
    public string AdminFullName { get; set; } = string.Empty;

    // ── Rentals tab ──────────────────────────────────────────────
    private IEnumerable<RentalDto> _activeRentals = [];
    public IEnumerable<RentalDto> ActiveRentals
    {
        get => _activeRentals;
        set => SetProperty(ref _activeRentals, value);
    }

    private IEnumerable<RentalDto> _overdueRentals = [];
    public IEnumerable<RentalDto> OverdueRentals
    {
        get => _overdueRentals;
        set => SetProperty(ref _overdueRentals, value);
    }

    private IEnumerable<RentalDto> _returnRequests = [];
    public IEnumerable<RentalDto> ReturnRequests
    {
        get => _returnRequests;
        set => SetProperty(ref _returnRequests, value);
    }

    private RentalDto? _selectedRental;
    public RentalDto? SelectedRental
    {
        get => _selectedRental;
        set
        {
            SetProperty(ref _selectedRental, value);
            CurrentLateFee = value != null ? value.OverdueDays * value.LateFeePerDay : 0;
        }
    }

    private RentalDto? _selectedReturnRequest;
    public RentalDto? SelectedReturnRequest
    {
        get => _selectedReturnRequest;
        set
        {
            SetProperty(ref _selectedReturnRequest, value);
            CurrentLateFee = value != null ? value.OverdueDays * value.LateFeePerDay : 0;
        }
    }

    private decimal _currentLateFee;
    public decimal CurrentLateFee
    {
        get => _currentLateFee;
        set => SetProperty(ref _currentLateFee, value);
    }

    // ── Inventory tab ─────────────────────────────────────────────
    private IEnumerable<BookDto> _inventoryList = [];
    public IEnumerable<BookDto> Inventory
    {
        get => _inventoryList;
        set => SetProperty(ref _inventoryList, value);
    }

    private BookDto? _selectedInventoryBook;
    public BookDto? SelectedInventoryBook
    {
        get => _selectedInventoryBook;
        set => SetProperty(ref _selectedInventoryBook, value);
    }

    // ── Edit book mode ────────────────────────────────────────────
    private bool _isEditingBook;
    public bool IsEditingBook { get => _isEditingBook; set => SetProperty(ref _isEditingBook, value); }

    private string _editTitle = string.Empty;
    public string EditTitle { get => _editTitle; set => SetProperty(ref _editTitle, value); }
    private string _editISBN = string.Empty;
    public string EditISBN { get => _editISBN; set => SetProperty(ref _editISBN, value); }
    private string _editPages = string.Empty;
    public string EditPages { get => _editPages; set => SetProperty(ref _editPages, value); }
    private string _editPublisher = string.Empty;
    public string EditPublisher { get => _editPublisher; set => SetProperty(ref _editPublisher, value); }
    private string _editYear = string.Empty;
    public string EditYear { get => _editYear; set => SetProperty(ref _editYear, value); }
    private Author? _editAuthor;
    public Author? EditAuthor { get => _editAuthor; set => SetProperty(ref _editAuthor, value); }
    private Category? _editCategory;
    public Category? EditCategory { get => _editCategory; set => SetProperty(ref _editCategory, value); }
    private ShelfLocation? _editShelf;
    public ShelfLocation? EditShelf { get => _editShelf; set => SetProperty(ref _editShelf, value); }

    private string _inventoryActionMessage = string.Empty;
    public string InventoryActionMessage
    {
        get => _inventoryActionMessage;
        set => SetProperty(ref _inventoryActionMessage, value);
    }

    private string _inventoryActionError = string.Empty;
    public string InventoryActionError
    {
        get => _inventoryActionError;
        set => SetProperty(ref _inventoryActionError, value);
    }

    // ── Add Book tab ──────────────────────────────────────────────
    private ObservableCollection<Author> _authors = [];
    public ObservableCollection<Author> Authors
    {
        get => _authors;
        set => SetProperty(ref _authors, value);
    }

    private ObservableCollection<Category> _categories = [];
    public ObservableCollection<Category> Categories
    {
        get => _categories;
        set => SetProperty(ref _categories, value);
    }

    private ObservableCollection<ShelfLocation> _shelves = [];
    public ObservableCollection<ShelfLocation> Shelves
    {
        get => _shelves;
        set => SetProperty(ref _shelves, value);
    }

    private string _newBookTitle = string.Empty;
    public string NewBookTitle { get => _newBookTitle; set => SetProperty(ref _newBookTitle, value); }

    private string _newBookISBN = string.Empty;
    public string NewBookISBN { get => _newBookISBN; set => SetProperty(ref _newBookISBN, value); }

    private string _newBookPages = string.Empty;
    public string NewBookPages { get => _newBookPages; set => SetProperty(ref _newBookPages, value); }

    private string _newBookPublisher = string.Empty;
    public string NewBookPublisher { get => _newBookPublisher; set => SetProperty(ref _newBookPublisher, value); }

    private string _newBookYear = string.Empty;
    public string NewBookYear { get => _newBookYear; set => SetProperty(ref _newBookYear, value); }

    private string _newBookCopyCount = "1";
    public string NewBookCopyCount { get => _newBookCopyCount; set => SetProperty(ref _newBookCopyCount, value); }

    private Author? _selectedNewAuthor;
    public Author? SelectedNewAuthor { get => _selectedNewAuthor; set => SetProperty(ref _selectedNewAuthor, value); }

    private Category? _selectedNewCategory;
    public Category? SelectedNewCategory { get => _selectedNewCategory; set => SetProperty(ref _selectedNewCategory, value); }

    private ShelfLocation? _selectedNewShelf;
    public ShelfLocation? SelectedNewShelf { get => _selectedNewShelf; set => SetProperty(ref _selectedNewShelf, value); }

    private string _addBookSuccess = string.Empty;
    public string AddBookSuccess { get => _addBookSuccess; set => SetProperty(ref _addBookSuccess, value); }

    private string _addBookError = string.Empty;
    public string AddBookError { get => _addBookError; set => SetProperty(ref _addBookError, value); }

    // Yeni yazar ekleme (Kitap Ekle formu içinde)
    private bool _showNewAuthorForm;
    public bool ShowNewAuthorForm
    {
        get => _showNewAuthorForm;
        set => SetProperty(ref _showNewAuthorForm, value);
    }

    private string _newAuthorFirstName = string.Empty;
    public string NewAuthorFirstName
    {
        get => _newAuthorFirstName;
        set => SetProperty(ref _newAuthorFirstName, value);
    }

    private string _newAuthorLastName = string.Empty;
    public string NewAuthorLastName
    {
        get => _newAuthorLastName;
        set => SetProperty(ref _newAuthorLastName, value);
    }

    private string _newAuthorError = string.Empty;
    public string NewAuthorError { get => _newAuthorError; set => SetProperty(ref _newAuthorError, value); }

    // ── Members tab ───────────────────────────────────────────────
    private IEnumerable<MemberDto> _members = [];
    public IEnumerable<MemberDto> Members
    {
        get => _members;
        set => SetProperty(ref _members, value);
    }

    private MemberDto? _selectedMember;
    public MemberDto? SelectedMember
    {
        get => _selectedMember;
        set
        {
            SetProperty(ref _selectedMember, value);
            if (value != null)
                _ = LoadMemberRentalsAsync(value.Id);
            else
                SelectedMemberRentals = [];
        }
    }

    private IEnumerable<RentalDto> _selectedMemberRentals = [];
    public IEnumerable<RentalDto> SelectedMemberRentals
    {
        get => _selectedMemberRentals;
        set => SetProperty(ref _selectedMemberRentals, value);
    }

    // ── Stats (Özet sekmesi) ──────────────────────────────────────
    public int StatTotalBooks    => Inventory.Count();
    public int StatActiveRentals => ActiveRentals.Count();
    public int StatOverdue       => ActiveRentals.Count(r => r.IsOverdue);
    public int StatTotalMembers  => Members.Count();

    // ── Shared ────────────────────────────────────────────────────
    private string _successMessage = string.Empty;
    public string SuccessMessage
    {
        get => _successMessage;
        set => SetProperty(ref _successMessage, value);
    }

    private string _activeTab = "Rentals";
    public string ActiveTab
    {
        get => _activeTab;
        set => SetProperty(ref _activeTab, value);
    }

    // ── Commands ──────────────────────────────────────────────────
    public RelayCommand SwitchToRentalsCommand => new(() => ActiveTab = "Rentals");
    public RelayCommand BackupDatabaseCommand => new(BackupDatabase);
    public RelayCommand SwitchToReturnRequestsCommand => new(() => ActiveTab = "ReturnRequests");
    public RelayCommand SwitchToInventoryCommand => new(() => ActiveTab = "Inventory");
    public RelayCommand SwitchToAddBookCommand => new(() => ActiveTab = "AddBook");
    public RelayCommand SwitchToMembersCommand => new(() => ActiveTab = "Members");
    public RelayCommand SwitchToSummaryCommand => new(() => ActiveTab = "Summary");
    public RelayCommand ToggleNewAuthorFormCommand => new(() =>
    {
        ShowNewAuthorForm = !ShowNewAuthorForm;
        NewAuthorFirstName = string.Empty;
        NewAuthorLastName = string.Empty;
        NewAuthorError = string.Empty;
    });
    public AsyncRelayCommand SaveAuthorCommand => new(SaveAuthorAsync);

    public RelayCommand LogoutCommand => new(() =>
    {
        AdminId = 0;
        AdminFullName = string.Empty;
        _nav.NavigateTo<RoleSelectionViewModel>();
    });

    public AsyncRelayCommand LoadCommand => new(LoadAsync);
    public AsyncRelayCommand ProcessReturnCommand => new(ProcessReturnAsync, () => SelectedRental != null);
    public AsyncRelayCommand ApproveReturnCommand => new(ApproveReturnAsync, () => SelectedReturnRequest != null);
    public AsyncRelayCommand AddBookCommand => new(AddBookAsync);
    public RelayCommand EditBookCommand => new(() =>
    {
        if (SelectedInventoryBook == null) return;
        EditTitle = SelectedInventoryBook.Title;
        EditISBN = SelectedInventoryBook.ISBN;
        EditPages = SelectedInventoryBook.PageCount.ToString();
        EditPublisher = SelectedInventoryBook.Publisher ?? string.Empty;
        EditYear = SelectedInventoryBook.PublishYear?.ToString() ?? string.Empty;
        EditAuthor = Authors.FirstOrDefault(a => a.FullName == SelectedInventoryBook.AuthorFullName);
        EditCategory = Categories.FirstOrDefault(c => c.Name == SelectedInventoryBook.CategoryName);
        EditShelf = Shelves.FirstOrDefault(s => s.PositionLabel == SelectedInventoryBook.ShelfPosition);
        InventoryActionMessage = string.Empty;
        InventoryActionError = string.Empty;
        IsEditingBook = true;
    }, () => SelectedInventoryBook != null);
    public RelayCommand CancelEditCommand => new(() => IsEditingBook = false);
    public AsyncRelayCommand SaveBookEditCommand => new(SaveBookEditAsync);
    public AsyncRelayCommand RemoveBookCommand => new(RemoveBookAsync, () => SelectedInventoryBook != null);
    public AsyncRelayCommand ToggleRentalCommand => new(ToggleRentalAsync, () => SelectedInventoryBook != null);
    public AsyncRelayCommand ToggleMemberCommand => new(ToggleMemberAsync, () => SelectedMember != null);

    // ── Load ──────────────────────────────────────────────────────
    private async Task LoadAsync()
    {
        IsBusy = true;
        ActiveRentals = await _rentals.GetAllActiveRentalsAsync();
        OverdueRentals = await _rentals.GetOverdueRentalsAsync();
        ReturnRequests = await _rentals.GetReturnRequestsAsync();
        Inventory = await _inventory.GetInventoryAsync();
        Members = await _inventory.GetAllMembersAsync();

        var authors = await _inventory.GetAuthorsAsync();
        var categories = await _inventory.GetCategoriesAsync();
        var shelves = await _inventory.GetShelvesAsync();
        Authors = new ObservableCollection<Author>(authors.OrderBy(a => a.LastName));
        Categories = new ObservableCollection<Category>(categories.OrderBy(c => c.Name));
        Shelves = new ObservableCollection<ShelfLocation>(shelves.OrderBy(s => s.PositionLabel));

        OnPropertyChanged(nameof(StatTotalBooks));
        OnPropertyChanged(nameof(StatActiveRentals));
        OnPropertyChanged(nameof(StatOverdue));
        OnPropertyChanged(nameof(StatTotalMembers));
        IsBusy = false;
    }

    private async Task LoadMemberRentalsAsync(int memberId)
    {
        var rentals = await _rentals.GetMemberRentalsAsync(memberId);
        SelectedMemberRentals = rentals.OrderByDescending(r => r.RentalDate);
    }

    // ── Return actions ────────────────────────────────────────────
    private async Task ProcessReturnAsync()
    {
        if (SelectedRental == null) return;
        IsBusy = true;
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
        var (success, lateFee) = await _rentals.ReturnBookAsync(SelectedRental.Id, AdminId);
        IsBusy = false;
        if (success)
        {
            SuccessMessage = lateFee > 0
                ? $"İade alındı. Gecikme ücreti: {lateFee:F2} TRY"
                : "Kitap zamanında iade edildi.";
            await LoadAsync();
        }
        else
            ErrorMessage = "İade işlemi başarısız.";
    }

    private async Task ApproveReturnAsync()
    {
        if (SelectedReturnRequest == null) return;
        IsBusy = true;
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
        var (success, lateFee) = await _rentals.ReturnBookAsync(SelectedReturnRequest.Id, AdminId);
        IsBusy = false;
        if (success)
        {
            SuccessMessage = lateFee > 0
                ? $"İade onaylandı. Gecikme ücreti: {lateFee:F2} TRY"
                : "İade onaylandı. Gecikme ücreti yok.";
            SelectedReturnRequest = null;
            await LoadAsync();
        }
        else
            ErrorMessage = "İade onaylanamadı.";
    }

    // ── Add Book ──────────────────────────────────────────────────
    private async Task AddBookAsync()
    {
        AddBookError = string.Empty;
        AddBookSuccess = string.Empty;

        if (SelectedNewAuthor == null) { AddBookError = "Yazar seçiniz."; return; }
        if (SelectedNewCategory == null) { AddBookError = "Kategori seçiniz."; return; }
        if (!int.TryParse(NewBookPages, out int pages) || pages <= 0)
        { AddBookError = "Geçerli bir sayfa sayısı giriniz."; return; }
        if (!int.TryParse(NewBookCopyCount, out int copies) || copies <= 0)
        { AddBookError = "Kopya sayısı en az 1 olmalıdır."; return; }

        int? year = null;
        if (!string.IsNullOrWhiteSpace(NewBookYear))
        {
            if (!int.TryParse(NewBookYear, out int y)) { AddBookError = "Geçerli bir yayın yılı giriniz."; return; }
            year = y;
        }

        IsBusy = true;
        var (success, error) = await _inventory.AddBookWithCopiesAsync(
            NewBookTitle, NewBookISBN, pages,
            string.IsNullOrWhiteSpace(NewBookPublisher) ? null : NewBookPublisher,
            year,
            SelectedNewAuthor.Id, SelectedNewCategory.Id, SelectedNewShelf?.Id,
            copies);
        IsBusy = false;

        if (success)
        {
            AddBookSuccess = $"\"{NewBookTitle}\" başarıyla eklendi ({copies} kopya).";
            NewBookTitle = string.Empty;
            NewBookISBN = string.Empty;
            NewBookPages = string.Empty;
            NewBookPublisher = string.Empty;
            NewBookYear = string.Empty;
            NewBookCopyCount = "1";
            SelectedNewAuthor = null;
            SelectedNewCategory = null;
            SelectedNewShelf = null;
            await LoadAsync();
        }
        else
            AddBookError = error;
    }

    // ── Remove / Toggle rental ────────────────────────────────────
    private async Task SaveBookEditAsync()
    {
        if (SelectedInventoryBook == null || EditAuthor == null || EditCategory == null) return;
        if (!int.TryParse(EditPages, out int pages) || pages <= 0)
        { InventoryActionError = "Geçerli sayfa sayısı giriniz."; return; }

        int? year = null;
        if (!string.IsNullOrWhiteSpace(EditYear) && int.TryParse(EditYear, out int y)) year = y;

        IsBusy = true;
        InventoryActionError = string.Empty;
        var (success, error) = await _inventory.UpdateBookDetailsAsync(
            SelectedInventoryBook.Id, EditTitle, EditISBN, pages,
            string.IsNullOrWhiteSpace(EditPublisher) ? null : EditPublisher,
            year, EditAuthor.Id, EditCategory.Id, EditShelf?.Id);
        IsBusy = false;

        if (success)
        {
            InventoryActionMessage = $"\"{EditTitle}\" güncellendi.";
            IsEditingBook = false;
            await LoadAsync();
        }
        else
            InventoryActionError = error;
    }

    private async Task RemoveBookAsync()
    {
        if (SelectedInventoryBook == null) return;
        if (!_dialog.Confirm(
            $"\"{SelectedInventoryBook.Title}\" kütüphaneden kalıcı olarak kaldırılacak.\nEmin misiniz?",
            "Kitabı Kaldır")) return;

        InventoryActionError = string.Empty;
        InventoryActionMessage = string.Empty;
        IsBusy = true;
        var (success, error) = await _inventory.DeleteBookAsync(SelectedInventoryBook.Id);
        IsBusy = false;
        if (success)
        {
            InventoryActionMessage = $"\"{SelectedInventoryBook.Title}\" kütüphaneden kaldırıldı.";
            SelectedInventoryBook = null;
            await LoadAsync();
        }
        else
            InventoryActionError = error;
    }

    private async Task SaveAuthorAsync()
    {
        NewAuthorError = string.Empty;
        if (string.IsNullOrWhiteSpace(NewAuthorFirstName) || string.IsNullOrWhiteSpace(NewAuthorLastName))
        {
            NewAuthorError = "Ad ve soyad gereklidir.";
            return;
        }
        IsBusy = true;
        var author = await _inventory.AddAuthorAsync(NewAuthorFirstName, NewAuthorLastName);
        Authors.Add(author);
        SelectedNewAuthor = author;
        ShowNewAuthorForm = false;
        NewAuthorFirstName = string.Empty;
        NewAuthorLastName = string.Empty;
        IsBusy = false;
    }

    private async Task ToggleMemberAsync()
    {
        if (SelectedMember == null) return;
        if (SelectedMember.IsActive &&
            !_dialog.Confirm(
                $"\"{SelectedMember.FullName}\" üyeliği pasifleştirilecek. Giriş yapamayacak.\nDevam?",
                "Üyeyi Pasifleştir")) return;

        InventoryActionError = string.Empty;
        InventoryActionMessage = string.Empty;
        IsBusy = true;
        var (_, isNowActive) = await _inventory.ToggleMemberActiveAsync(SelectedMember.Id);
        IsBusy = false;
        InventoryActionMessage = isNowActive
            ? $"{SelectedMember.FullName} üyeliği aktifleştirildi."
            : $"{SelectedMember.FullName} üyeliği pasifleştirildi.";
        await LoadAsync();
    }

    private void BackupDatabase()
    {
        try
        {
            var src = System.IO.Path.Combine(AppContext.BaseDirectory, "library.db");
            if (!System.IO.File.Exists(src))
            {
                _dialog.ShowError("library.db dosyası bulunamadı.", "Yedekleme Hatası");
                return;
            }
            var backupDir = System.IO.Path.Combine(AppContext.BaseDirectory, "backups");
            System.IO.Directory.CreateDirectory(backupDir);
            var dst = System.IO.Path.Combine(backupDir, $"library_backup_{DateTime.Now:yyyyMMdd_HHmmss}.db");
            System.IO.File.Copy(src, dst);
            _dialog.ShowInfo($"Yedek oluşturuldu:\n{System.IO.Path.GetFileName(dst)}", "Yedekleme Başarılı");
        }
        catch (Exception ex)
        {
            _dialog.ShowError($"Yedekleme başarısız: {ex.Message}", "Hata");
        }
    }

    private async Task ToggleRentalAsync()
    {
        if (SelectedInventoryBook == null) return;
        InventoryActionError = string.Empty;
        InventoryActionMessage = string.Empty;
        IsBusy = true;
        var (success, isNowAvailable) = await _inventory.ToggleRentalAvailabilityAsync(SelectedInventoryBook.Id);
        IsBusy = false;
        if (success)
        {
            InventoryActionMessage = isNowAvailable
                ? $"\"{SelectedInventoryBook.Title}\" kiralamaya açıldı."
                : $"\"{SelectedInventoryBook.Title}\" kiralamaya kapatıldı.";
            await LoadAsync();
        }
        else
            InventoryActionError = "İşlem başarısız.";
    }
}
