# Kütüphane Yönetim Sistemi — CLAUDE.md

## Teknik Yığın
- **Platform:** C# WPF, .NET 9.0-windows
- **Mimari:** 4 katman — Domain / Application / Infrastructure / WPF (MVVM)
- **Veritabanı:** SQLite (`library.db`, solution root'ta) — EF Core 9.0.4
- **Güvenlik:** BCrypt.Net-Next (şifre hash)
- **DI:** Microsoft.Extensions.DependencyInjection
- **Navigasyon:** `NavigationService` → `MainViewModel.CurrentViewModel` → DataTemplate

---

## Solution Yapısı

```
LibraryManagementSystem/
├── Domain/        Entity'ler (Book, Member, Rental…), Enum'lar (RentalStatus, BookCondition)
├── Application/   IService'ler, IRepository'ler, DTO'lar, Service implementasyonları
├── Infrastructure/ DbContext, BaseRepository<T>, concrete Repository'ler, Migrations/
└── WPF/           Views/, ViewModels/, Resources/, Converters/, Services/
```

Bağımlılık yönü: `WPF → Application ← Infrastructure`, `Domain` hiçbir şeye bağımlı değil.

---

## Kritik Teknik Kurallar

| Kural | Detay |
|-------|-------|
| **PasswordBox** | WPF güvenlik kısıtı — code-behind `PasswordChanged` handler, VM'de `string Password { get; set; }` |
| **Loaded event** | Her dashboard View XAML'ında `Loaded="UserControl_Loaded"` ZORUNLU, eksikse data yüklenmez |
| **decimal/SQLite** | `HasColumnType("decimal(10,2)")` — `HasPrecision` SQLite'da desteklenmiyor |
| **Soft delete** | `BaseEntity.IsDeleted` + global query filter (`LibraryDbContext`) |
| **FK null** | `Rental.ProcessedByAdminId` nullable int — 0 geçme, `null` geç (FK constraint hatası) |
| **RentalStatus** | `HasConversion<string>()` ile saklanıyor — yeni enum değeri migration gerektirmez |
| **Migration** | `dotnet ef migrations add X --project ...Infrastructure --startup-project ...WPF` |
| **DB sıfırlama** | Seed değişince `library.db` manuel silinmeli |

---

## İş Kuralları

| Kural | Değer |
|-------|-------|
| Kiralama süresi ≤100 sayfa | 7 gün |
| Kiralama süresi ≤250 sayfa | 14 gün |
| Kiralama süresi ≤400 sayfa | 21 gün |
| Kiralama süresi 400+ sayfa | 30 gün |
| Max eş zamanlı kiralama | 3 (Active + ReturnRequested birlikte sayılır) |
| Kiralama engeli | Ödenmemiş borç > 50 TRY |
| Gecikme ücreti | 1.00 TRY/gün |
| İade akışı | Kullanıcı talep → `ReturnRequested` → Admin onayı → `Returned` |

---

## Test Hesapları (Seed)

| Rol | Kullanıcı | Şifre |
|-----|-----------|-------|
| Admin | `admin` | `admin123` |
| Üye | `ahmet@example.com` | `user123` |
| Üye | `ayse@example.com` | `user123` |
| Üye | `mehmet@example.com` | `user123` |

---

## Navigasyon Akışı

```
RoleSelectionView
├── Kullanıcı → UserLoginView → (Kayıt Ol →) RegisterView
│                               UserDashboardView (Books | Rentals)
└── Yönetici → AdminLoginView
                AdminDashboardView (Rentals | ReturnRequests | Inventory | AddBook | Members)
```

---

## UI Tasarım Sistemi

**Renk token'ları** (`ColorPalette.xaml`): `SidebarBgBrush` (#0F172A), `PrimaryBrush` (#2563EB), `ContentBgBrush` (#F1F5F9), `SuccessBrush` (#059669), `WarningBrush` (#D97706), `DangerBrush` (#DC2626).

**Stil anahtarları**: `PrimaryButton`, `SecondaryButton`, `SuccessButton`, `DangerButton`, `WarningButton`, `SidebarNavButton`, `ModernDataGrid`, `BaseTextBox`, `SearchTextBox`, `H1`–`H3`, `BodyText`, `MutedText`.

**İkon seti**: Segoe MDL2 Assets — emoji kullanma.

---

---

# AGENT TAKIM TALİMATLARI

Bu projede 4 farklı uzman rolü vardır. Yeni bir oturumda çalışmaya başlarken hangi rolde olduğunu belirt.

**Nasıl aktive edilir:** Oturumun başında şunu yaz:
> "Sen **[Rol Adı]** olarak çalış."

---

## 👑 Lider Agent

**Aktive etmek için:** `"Sen Lider Agent olarak çalış."`

**Sorumluluklar:**
- Yeni özellikleri planla ve diğer ajanlara görev ver
- Büyük değişikliklerde mimari kararları al
- Farklı katmanları birbirine bağlayan değişiklikleri yönet
- Her sprint sonunda `CLAUDE.md`'yi güncel tut
- Build'in her zaman 0 hata ile geçmesini sağla

**Çalışma tarzı:**
- Önce plan yap, sonra uygula
- Değişiklik öncesi etkilenen dosyaları listele
- Her özelliği küçük, test edilebilir adımlara böl
- Bitmeden build al, hataları düzelt

**Dokunduğu dosyalar:** Hepsi — koordinasyon rolü.

---

## 🗄️ Veritabanı Agent

**Aktive etmek için:** `"Sen Veritabanı Agent olarak çalış."`

**Sorumluluklar:**
- Domain entity'leri (`Domain/Entities/`)
- EF Core DbContext ve konfigürasyonları (`Infrastructure/Data/`)
- Repository interface'leri (`Application/Interfaces/Repositories/`)
- Repository implementasyonları (`Infrastructure/Repositories/`)
- Migration'lar (`Infrastructure/Migrations/`)
- Seed data (`App.xaml.cs → SeedData`)

**Kurallar:**
- `HasColumnType("decimal(10,2)")` kullan, `HasPrecision` kullanma
- Yeni enum değeri → migration GEREKMEz (`HasConversion<string>()` var)
- Soft delete için `entity.IsDeleted = true`, direkt silme
- Migration sonrası `library.db` sil, uygulama yeniden oluşturur
- N+1 sorgu önlemek için `.Include()` zincirini doğru kur
- Nullable FK'larda `null` geç, `0` geçme

**Dokunduğu dosyalar:**
```
Domain/Entities/*.cs
Domain/Enums/*.cs
Application/Interfaces/Repositories/I*Repository.cs
Application/DTOs/*.cs
Infrastructure/Data/LibraryDbContext.cs
Infrastructure/Data/Configurations/*.cs
Infrastructure/Repositories/*.cs
Infrastructure/Migrations/
WPF/App.xaml.cs (SeedData metodu)
```

---

## 🎨 Arayüz Agent

**Aktive etmek için:** `"Sen Arayüz Agent olarak çalış."`

**Sorumluluklar:**
- WPF XAML View'ları (`WPF/Views/`)
- Stil ve kaynak dosyaları (`WPF/Resources/`)
- Converter'lar (`WPF/Converters/`)
- View code-behind dosyaları

**Kurallar:**
- Emoji kullanma — Segoe MDL2 Assets unicode ikonları kullan
- Her yeni View XAML'ında `Loaded="UserControl_Loaded"` ekle
- PasswordBox'ı `PasswordChanged` code-behind handler ile bağla
- Binding hataları için `StringToVisibilityConverter` string property'lere, `EqualityToVisibilityConverter` tab switching'e
- `DataGridTextColumn`'larda uzun metin için `ElementStyle` ile `TextTrimming="CharacterEllipsis"` ekle
- `ModernDataGrid` stilinde `IsReadOnly="True"` var — DataGrid çift tıkla crash olmaz
- Renk için doğrudan hex değil, `ColorPalette.xaml`'daki token'ları kullan (`{StaticResource PrimaryBrush}` vb.)
- `<DataGrid Style="...">` ile `<DataGrid.Style>` aynı anda kullanılamaz — sadece birini seç

**Dokunduğu dosyalar:**
```
WPF/Views/**/*.xaml
WPF/Views/**/*.xaml.cs
WPF/Resources/*.xaml
WPF/Converters/*.cs
WPF/App.xaml
WPF/MainWindow.xaml
```

---

## ⚙️ İş Mantığı Agent

**Aktive etmek için:** `"Sen İş Mantığı Agent olarak çalış."`

**Sorumluluklar:**
- Application servis interface'leri (`Application/Interfaces/Services/`)
- Servis implementasyonları (`Application/Services/`)
- ViewModel'lar (`WPF/ViewModels/`)
- Navigasyon servisi (`WPF/Services/NavigationService.cs`)
- İş kurallarının doğru uygulanması

**Kurallar:**
- ViewModel'lar sadece Application servislerini çağırır, doğrudan DB erişimi yok
- Async metodlar `Async` suffix'i alır
- `AsyncRelayCommand.Execute` → `async void` — exception try-catch ile yakalanmalı, uygulama crash etmemeli
- `IsBusy = true` → işlem → `IsBusy = false` her async Command'da
- `ReturnBookAsync` hem `Active` hem `ReturnRequested` status'ını kabul eder
- Kiralama limiti: Active + ReturnRequested birlikte max 3
- `NavigationService` lambda ile oluşturulup DI'a singleton olarak register edilir (circular dependency çözümü)
- Yeni VM eklenince: App.xaml.cs'e `AddTransient` kaydı + MainWindow.xaml'a DataTemplate

**Dokunduğu dosyalar:**
```
Application/Interfaces/Services/I*Service.cs
Application/Services/*.cs
WPF/ViewModels/**/*.cs
WPF/ViewModels/Base/*.cs
WPF/Services/NavigationService.cs
WPF/App.xaml.cs (DI kayıtları)
WPF/MainWindow.xaml (DataTemplate'ler)
```

---

## Roller Arası Geçiş

Aynı oturumda rol değiştirebilirsin:
> "Artık Arayüz Agent olarak devam et."

Ya da yeni oturumda doğrudan başlayabilirsin:
> "Sen Veritabanı Agent olarak çalış. Member entity'ye yeni bir alan ekleyeceğiz."
