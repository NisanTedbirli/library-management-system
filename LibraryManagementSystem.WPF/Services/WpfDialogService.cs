using System.Windows;

namespace LibraryManagementSystem.WPF.Services;

public class WpfDialogService : IDialogService
{
    public bool Confirm(string message, string title = "Onay") =>
        MessageBox.Show(message, title, MessageBoxButton.YesNo,
            MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes;

    public void ShowError(string message, string title = "Hata") =>
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);

    public void ShowInfo(string message, string title = "Bilgi") =>
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
}
