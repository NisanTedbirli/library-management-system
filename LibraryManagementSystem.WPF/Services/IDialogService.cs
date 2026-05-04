namespace LibraryManagementSystem.WPF.Services;

public interface IDialogService
{
    bool Confirm(string message, string title = "Onay");
    void ShowError(string message, string title = "Hata");
    void ShowInfo(string message, string title = "Bilgi");
}
