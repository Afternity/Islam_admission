using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace Roster;

public partial class PlayerEditor : Page
{
    private readonly Func<PlayerEditor, bool> _save;

    internal string PlayerName => NameBox.Text.Trim();
    internal int PlayerAge { get; private set; }
    internal string PlayerPosition => (string)((ComboBoxItem)PositionBox.SelectedItem).Content;
    internal int TeamId => (int)TeamBox.SelectedValue;
    internal byte[]? Photo { get; private set; }

    internal PlayerEditor(IReadOnlyList<Team> teams, Player? player, Func<PlayerEditor, bool> save)
    {
        _save = save;
        InitializeComponent();
        TeamBox.ItemsSource = teams;
        if (player is null) return;

        NameBox.Text = player.Name;
        AgeBox.Text = player.Age.ToString();
        PositionBox.SelectedItem = PositionBox.Items.Cast<ComboBoxItem>()
            .FirstOrDefault(item => Equals(item.Content, player.Position));
        TeamBox.SelectedValue = player.TeamId;
        Photo = player.Photo;
        Preview.Source = PlayerPhoto.Decode(Photo);
        PhotoPlaceholder.Visibility = Photo is null ? Visibility.Visible : Visibility.Collapsed;
    }

    private void ChoosePhoto(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png" };
        if (dialog.ShowDialog(Window.GetWindow(this)) != true) return;
        try
        {
            var file = new FileInfo(dialog.FileName);
            if (file.Length is <= 0 or > 5 * 1024 * 1024)
            {
                MessageBox.Show(Window.GetWindow(this), "Выберите изображение размером до 5 МБ.");
                return;
            }

            var bytes = File.ReadAllBytes(file.FullName);
            Preview.Source = PlayerPhoto.Decode(bytes);
            Photo = bytes;
            PhotoPlaceholder.Visibility = Visibility.Collapsed;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException or FormatException)
        {
            MessageBox.Show(Window.GetWindow(this), "Не удалось открыть выбранное изображение.");
        }
    }

    private void GoBack(object sender, RoutedEventArgs e)
    {
        if (NavigationService?.CanGoBack == true) NavigationService.GoBack();
    }

    private void Save(object sender, RoutedEventArgs e)
    {
        if (PlayerName.Length == 0 || !int.TryParse(AgeBox.Text, out var age) ||
            age is < 1 or > 100 || PositionBox.SelectedItem is null || TeamBox.SelectedValue is null)
        {
            MessageBox.Show(Window.GetWindow(this), "Заполните ФИО, позицию и команду. Возраст должен быть от 1 до 100.");
            return;
        }

        PlayerAge = age;
        if (_save(this)) GoBack(sender, e);
    }
}
