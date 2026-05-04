using System.Windows.Controls;
using LibraryManagementSystem.WPF.ViewModels.Admin;

namespace LibraryManagementSystem.WPF.Views.Admin;

public partial class AdminDashboardView : UserControl
{
    public AdminDashboardView() => InitializeComponent();

    private void UserControl_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is AdminDashboardViewModel vm)
            vm.LoadCommand.Execute(null);
    }
}
