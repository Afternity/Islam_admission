using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Microsoft.EntityFrameworkCore;

namespace Roster;

public partial class RosterPage : Page
{
    private List<Player> _players = [];
    private List<Team> _teams = [];

    public RosterPage()
    {
        InitializeComponent();
        SortBox.SelectedIndex = 0;
        Loaded += InitializePage;
    }

    private void InitializePage(object sender, RoutedEventArgs e)
    {
        Loaded -= InitializePage;
        RunDatabaseAction(() =>
        {
            using var db = new RosterContext();
            db.Initialize();
            _teams = db.Teams.OrderBy(team => team.Name).ToList();
            TeamFilter.ItemsSource = new[] { new Team { Name = "Все команды" } }.Concat(_teams);
            TeamFilter.SelectedIndex = 0;
            ReloadPlayers();
        });
    }

    private void ReloadPlayers()
    {
        using var db = new RosterContext();
        _players = db.Players.AsNoTracking().Include(player => player.Team).ToList();
        ApplyFilters();
    }

    private void FiltersChanged(object sender, RoutedEventArgs e)
    {
        if (PlayersGrid is not null) ApplyFilters();
    }

    private void ApplyFilters()
    {
        var query = SearchBox.Text.Trim();
        var teamId = (TeamFilter.SelectedItem as Team)?.Id ?? 0;
        var visible = _players.Where(player =>
            (teamId == 0 || player.TeamId == teamId) &&
            (player.Name.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
             player.Position.Contains(query, StringComparison.CurrentCultureIgnoreCase)));
        var sorted = SortBox.SelectedIndex == 1
            ? visible.OrderBy(player => player.Age).ThenBy(player => player.Name).ToList()
            : visible.OrderBy(player => player.Name).ToList();
        PlayersGrid.ItemsSource = sorted;
        StatusText.Text = $"Игроков: {sorted.Count}";
    }

    private void AddPlayer(object sender, RoutedEventArgs e) => OpenEditor(null);

    private void EditPlayer(object sender, RoutedEventArgs e)
    {
        if (PlayersGrid.SelectedItem is Player player) OpenEditor(player);
        else MessageBox.Show(Window.GetWindow(this), "Выберите игрока для редактирования.");
    }

    private void OpenEditor(Player? player)
    {
        if (_teams.Count == 0) return;
        NavigationService?.Navigate(new PlayerEditor(_teams, player, editor => SavePlayer(player, editor)));
    }

    private bool SavePlayer(Player? player, PlayerEditor editor)
    {
        return RunDatabaseAction(() =>
        {
            using var db = new RosterContext();
            var entry = player is null
                ? db.Players.Add(new Player()).Entity
                : db.Players.Find(player.Id) ?? throw new InvalidOperationException("Игрок уже удалён.");
            entry.Name = editor.PlayerName;
            entry.Age = editor.PlayerAge;
            entry.Position = editor.PlayerPosition;
            entry.TeamId = editor.TeamId;
            entry.Photo = editor.Photo;
            db.SaveChanges();
            ReloadPlayers();
        });
    }

    private void DeletePlayer(object sender, RoutedEventArgs e)
    {
        if (PlayersGrid.SelectedItem is not Player player)
        {
            MessageBox.Show(Window.GetWindow(this), "Выберите игрока для удаления.");
            return;
        }
        if (MessageBox.Show(Window.GetWindow(this), $"Удалить игрока «{player.Name}»?", "Удаление", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            return;

        RunDatabaseAction(() =>
        {
            using var db = new RosterContext();
            var current = db.Players.Find(player.Id);
            if (current is not null)
            {
                db.Players.Remove(current);
                db.SaveChanges();
            }
            ReloadPlayers();
        });
    }

    private void ShowReport(object sender, RoutedEventArgs e)
    {
        if (_teams.Count == 0) return;
        NavigationService?.Navigate(new RosterReport(_teams, _players, (TeamFilter.SelectedItem as Team)?.Id ?? 0));
    }

    private bool RunDatabaseAction(Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (Exception ex) when (ex is Microsoft.Data.SqlClient.SqlException or DbUpdateException or InvalidOperationException)
        {
            StatusText.Text = "Операция с SQL Server не выполнена";
            MessageBox.Show(Window.GetWindow(this), ex.GetBaseException().Message, "SQL Server", MessageBoxButton.OK, MessageBoxImage.Error);
            return false;
        }
    }
}
