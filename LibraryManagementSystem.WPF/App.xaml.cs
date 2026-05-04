using System.IO;
using System.Windows;
using LibraryManagementSystem.Application.Interfaces.Repositories;
using Serilog;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Application.Services;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.Data;
using LibraryManagementSystem.Infrastructure.Repositories;
using LibraryManagementSystem.WPF.Services;
using LibraryManagementSystem.WPF.ViewModels;
using LibraryManagementSystem.WPF.ViewModels.Admin;
using LibraryManagementSystem.WPF.ViewModels.Auth;
using LibraryManagementSystem.WPF.ViewModels.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.WPF;

public partial class App : System.Windows.Application
{
    private ServiceProvider _serviceProvider = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Serilog — günlük dosyaya yaz
        var logDir = Path.Combine(AppContext.BaseDirectory, "logs");
        Directory.CreateDirectory(logDir);
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File(
                Path.Combine(logDir, "app-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 30,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();

        // Beklenmeyen hataları yakala
        DispatcherUnhandledException += (s, ex) =>
        {
            Log.Fatal(ex.Exception, "Beklenmeyen hata yakalandı");
            MessageBox.Show(
                $"Beklenmeyen bir hata oluştu. Detaylar logs/ klasöründe kaydedildi.\n\n{ex.Exception.Message}",
                "Uygulama Hatası", MessageBoxButton.OK, MessageBoxImage.Error);
            ex.Handled = true;
        };

        Log.Information("=== Kütüphane Yönetim Sistemi başlatılıyor ===");

        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var services = new ServiceCollection();

        services.AddDbContext<LibraryDbContext>(opts =>
            opts.UseSqlite(config.GetConnectionString("LibraryDb")));

        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IMemberRepository, MemberRepository>();
        services.AddScoped<IAdminRepository, AdminRepository>();
        services.AddScoped<IRentalRepository, RentalRepository>();
        services.AddScoped<IBookCopyRepository, BookCopyRepository>();
        services.AddScoped<IShelfLocationRepository, ShelfLocationRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IAuthorRepository, AuthorRepository>();

        services.AddSingleton<IDialogService, WpfDialogService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<IRentalService, RentalService>();
        services.AddScoped<IInventoryService, InventoryService>();

        var mainVm = new MainViewModel();
        services.AddSingleton(mainVm);

        services.AddSingleton<INavigationService>(sp =>
            new NavigationService(sp, vm => mainVm.CurrentViewModel = vm));

        services.AddTransient<RoleSelectionViewModel>();
        services.AddTransient<UserLoginViewModel>();
        services.AddTransient<AdminLoginViewModel>();
        services.AddTransient<RegisterViewModel>();
        services.AddTransient<UserDashboardViewModel>();
        services.AddTransient<AdminDashboardViewModel>();

        _serviceProvider = services.BuildServiceProvider();

        using (var scope = _serviceProvider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
            Log.Information("Veritabanı migration uygulanıyor...");
            db.Database.Migrate();
            SeedData(db);
            Log.Information("Gecikmiş kiralamalar kontrol ediliyor...");
            var rentalService = scope.ServiceProvider.GetRequiredService<IRentalService>();
            rentalService.MarkOverdueRentalsAsync().GetAwaiter().GetResult();
        }

        Log.Information("Uygulama hazır.");
        var nav = _serviceProvider.GetRequiredService<INavigationService>();
        nav.NavigateTo<RoleSelectionViewModel>();

        var mainWindow = new MainWindow(mainVm);
        mainWindow.Show();
    }

    private static void SeedData(LibraryDbContext db)
    {
        if (db.Admins.Any()) return;

        // Admin
        db.Admins.Add(new Admin
        {
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            FullName = "Sistem Yöneticisi",
            IsActive = true
        });

        // Categories
        var roman      = new Category { Name = "Roman",             Description = "Türk ve dünya romanları" };
        var klasik     = new Category { Name = "Dünya Klasikleri",  Description = "Kalıcı eserler" };
        var bilimKurgu = new Category { Name = "Bilim Kurgu",       Description = "Gelecek ve teknoloji" };
        var tarih      = new Category { Name = "Tarih & Biyografi", Description = "Tarihsel ve biyografik eserler" };
        var felsefe    = new Category { Name = "Felsefe",           Description = "Düşünce ve felsefe" };
        var bilim      = new Category { Name = "Bilim",             Description = "Popüler bilim" };
        var cocuk      = new Category { Name = "Çocuk & Gençlik",   Description = "Genç okuyuculara" };
        db.Categories.AddRange(roman, klasik, bilimKurgu, tarih, felsefe, bilim, cocuk);

        // Shelves
        var sA1 = new ShelfLocation { AisleCode = "A", ShelfNumber = 1 };
        var sA2 = new ShelfLocation { AisleCode = "A", ShelfNumber = 2 };
        var sB1 = new ShelfLocation { AisleCode = "B", ShelfNumber = 1 };
        var sB2 = new ShelfLocation { AisleCode = "B", ShelfNumber = 2 };
        var sC1 = new ShelfLocation { AisleCode = "C", ShelfNumber = 1 };
        var sC2 = new ShelfLocation { AisleCode = "C", ShelfNumber = 2 };
        db.ShelfLocations.AddRange(sA1, sA2, sB1, sB2, sC1, sC2);

        // Authors
        var pamuk    = new Author { FirstName = "Orhan",            LastName = "Pamuk" };
        var kemal    = new Author { FirstName = "Yaşar",            LastName = "Kemal" };
        var safak    = new Author { FirstName = "Elif",             LastName = "Şafak" };
        var ali      = new Author { FirstName = "Sabahattin",       LastName = "Ali" };
        var tanpinar = new Author { FirstName = "Ahmet Hamdi",      LastName = "Tanpınar" };
        var safa     = new Author { FirstName = "Peyami",           LastName = "Safa" };
        var umit     = new Author { FirstName = "Ahmet",            LastName = "Ümit" };
        var dosto    = new Author { FirstName = "Fyodor",           LastName = "Dostoyevski" };
        var tolstoy  = new Author { FirstName = "Leo",              LastName = "Tolstoy" };
        var kafka    = new Author { FirstName = "Franz",            LastName = "Kafka" };
        var marquez  = new Author { FirstName = "Gabriel García",   LastName = "Márquez" };
        var orwell   = new Author { FirstName = "George",           LastName = "Orwell" };
        var camus    = new Author { FirstName = "Albert",           LastName = "Camus" };
        var harari   = new Author { FirstName = "Yuval Noah",       LastName = "Harari" };
        var asimov   = new Author { FirstName = "Isaac",            LastName = "Asimov" };
        var herbert  = new Author { FirstName = "Frank",            LastName = "Herbert" };
        var hawking  = new Author { FirstName = "Stephen",          LastName = "Hawking" };
        var nietzsche= new Author { FirstName = "Friedrich",        LastName = "Nietzsche" };
        var taleb    = new Author { FirstName = "Nassim Nicholas",  LastName = "Taleb" };
        var exupery  = new Author { FirstName = "Antoine de",       LastName = "Saint-Exupéry" };
        db.Authors.AddRange(pamuk, kemal, safak, ali, tanpinar, safa, umit,
                            dosto, tolstoy, kafka, marquez, orwell, camus,
                            harari, asimov, herbert, hawking, nietzsche, taleb, exupery);

        db.SaveChanges();

        // Books (25 adet)
        var books = new[]
        {
            (title:"Benim Adım Kırmızı",        isbn:"9789750719387", pages:416, author:pamuk,    cat:roman,      shelf:sA1, pub:"YKY",      year:1998),
            (title:"Kar",                         isbn:"9789750718472", pages:438, author:pamuk,    cat:roman,      shelf:sA1, pub:"YKY",      year:2002),
            (title:"Masumiyet Müzesi",            isbn:"9789750723391", pages:592, author:pamuk,    cat:roman,      shelf:sA1, pub:"YKY",      year:2008),
            (title:"İnce Memed",                  isbn:"9789750718854", pages:564, author:kemal,    cat:roman,      shelf:sA2, pub:"YKY",      year:1955),
            (title:"Aşk",                         isbn:"9789751031396", pages:396, author:safak,    cat:roman,      shelf:sA2, pub:"Doğan",    year:2009),
            (title:"Baba ve Piç",                 isbn:"9789750719394", pages:528, author:safak,    cat:roman,      shelf:sA2, pub:"Doğan",    year:2006),
            (title:"İçimizdeki Şeytan",           isbn:"9789750718403", pages:248, author:ali,      cat:roman,      shelf:sB1, pub:"YKY",      year:1940),
            (title:"Kürk Mantolu Madonna",        isbn:"9789750718410", pages:176, author:ali,      cat:roman,      shelf:sB1, pub:"YKY",      year:1943),
            (title:"Huzur",                       isbn:"9789750726873", pages:340, author:tanpinar, cat:roman,      shelf:sB1, pub:"Dergah",   year:1949),
            (title:"Dokuzuncu Hariciye Koğuşu",   isbn:"9789750718588", pages:178, author:safa,     cat:roman,      shelf:sB2, pub:"Ötüken",   year:1930),
            (title:"Suç ve Ceza",                 isbn:"9789750718892", pages:576, author:dosto,    cat:klasik,     shelf:sB2, pub:"İş Bankası",year:1866),
            (title:"Karamazov Kardeşler",         isbn:"9789750718915", pages:840, author:dosto,    cat:klasik,     shelf:sB2, pub:"İş Bankası",year:1880),
            (title:"Savaş ve Barış",              isbn:"9789750718939", pages:1296,author:tolstoy,  cat:klasik,     shelf:sC1, pub:"İş Bankası",year:1869),
            (title:"Dönüşüm",                     isbn:"9789750718946", pages:96,  author:kafka,    cat:klasik,     shelf:sC1, pub:"Can",       year:1915),
            (title:"Yüzyıllık Yalnızlık",         isbn:"9789750718953", pages:422, author:marquez,  cat:klasik,     shelf:sC1, pub:"Can",       year:1967),
            (title:"1984",                        isbn:"9789750718960", pages:328, author:orwell,   cat:klasik,     shelf:sC2, pub:"Can",       year:1949),
            (title:"Yabancı",                     isbn:"9789750718977", pages:158, author:camus,    cat:klasik,     shelf:sC2, pub:"Can",       year:1942),
            (title:"Vakıf",                       isbn:"9789750718984", pages:256, author:asimov,   cat:bilimKurgu, shelf:sC2, pub:"İthaki",    year:1951),
            (title:"Dune",                        isbn:"9789750718991", pages:896, author:herbert,  cat:bilimKurgu, shelf:sA1, pub:"İthaki",    year:1965),
            (title:"Sapiens",                     isbn:"9789750745447", pages:512, author:harari,   cat:tarih,      shelf:sA2, pub:"Kolektif",  year:2011),
            (title:"Homo Deus",                   isbn:"9789750745454", pages:458, author:harari,   cat:tarih,      shelf:sA2, pub:"Kolektif",  year:2015),
            (title:"Zamanın Kısa Tarihi",         isbn:"9789750745461", pages:260, author:hawking,  cat:bilim,      shelf:sB1, pub:"Alfa",      year:1988),
            (title:"Böyle Söyledi Zerdüşt",       isbn:"9789750745478", pages:380, author:nietzsche,cat:felsefe,    shelf:sB2, pub:"İş Bankası",year:1885),
            (title:"Siyah Kuğu",                  isbn:"9789750745485", pages:444, author:taleb,    cat:bilim,      shelf:sC1, pub:"Varlık",    year:2007),
            (title:"Küçük Prens",                 isbn:"9789750745492", pages:96,  author:exupery,  cat:cocuk,      shelf:sC2, pub:"Can",       year:1943),
        };

        var bookEntities = books.Select(b => new Book
        {
            Title                = b.title,
            ISBN                 = b.isbn,
            PageCount            = b.pages,
            Author               = b.author,
            Category             = b.cat,
            ShelfLocation        = b.shelf,
            Publisher            = b.pub,
            PublishYear          = b.year,
            IsAvailableForRental = true
        }).ToList();
        db.Books.AddRange(bookEntities);
        db.SaveChanges();

        // 3 copies per book
        var copies = bookEntities.SelectMany(book =>
            Enumerable.Range(1, 3).Select(n => new BookCopy { BookId = book.Id, CopyNumber = n }));
        db.BookCopies.AddRange(copies);

        // Test members
        db.Members.AddRange(
            new Member { FirstName = "Ahmet",  LastName = "Yılmaz", Email = "ahmet@example.com",
                         PasswordHash = BCrypt.Net.BCrypt.HashPassword("user123"), PhoneNumber = "5551234567" },
            new Member { FirstName = "Ayşe",   LastName = "Kara",   Email = "ayse@example.com",
                         PasswordHash = BCrypt.Net.BCrypt.HashPassword("user123"), PhoneNumber = "5559876543" },
            new Member { FirstName = "Mehmet", LastName = "Demir",  Email = "mehmet@example.com",
                         PasswordHash = BCrypt.Net.BCrypt.HashPassword("user123"), PhoneNumber = "5553456789" }
        );

        db.SaveChanges();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Log.Information("=== Uygulama kapatılıyor ===");
        Log.CloseAndFlush();
        _serviceProvider?.Dispose();
        base.OnExit(e);
    }
}
