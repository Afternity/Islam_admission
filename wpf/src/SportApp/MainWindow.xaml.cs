using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Roster;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentFrame.Navigate(new RosterPage());
    }

    private void PageChanged(object sender, NavigationEventArgs e)
    {
        PageTitle.Text = (e.Content as Page)?.Title ?? "Состав команд";
        BackButton.IsEnabled = ContentFrame.CanGoBack;
    }

    private void GoBack(object sender, RoutedEventArgs e)
    {
        if (ContentFrame.CanGoBack) ContentFrame.GoBack();
    }
}
