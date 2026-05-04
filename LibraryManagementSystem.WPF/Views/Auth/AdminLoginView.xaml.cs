using System.Windows.Controls;
using LibraryManagementSystem.WPF.ViewModels.Auth;

namespace LibraryManagementSystem.WPF.Views.Auth;

public partial class AdminLoginView : UserControl
{
    public AdminLoginView() => InitializeComponent();

    private void PasswordBox_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is AdminLoginViewModel vm)
            vm.Password = PasswordBox.Password;
    }
}
