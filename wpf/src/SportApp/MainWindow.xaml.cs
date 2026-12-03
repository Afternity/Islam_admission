using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;

namespace Roster;

public partial class MainWindow : Window
{
    private List<Player> _players = [];
    private List<Team> _teams = [];
    private int? _playerId;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => RunDatabaseAction(() =>
        {
            using var db = new RosterContext();
            db.Database.EnsureCreated();
            _teams = db.Teams.OrderBy(team => team.Name).ToList();
            TeamBox.ItemsSource = _teams;
            TeamFilter.ItemsSource = new[] { new Team { Name = "Все команды" } }.Concat(_teams);
            TeamFilter.SelectedIndex = 0;
            ReloadPlayers();
        });
    }

    private void ReloadPlayers()
    {
        using var db = new RosterContext();
        _players = db.Players.AsNoTracking().Include(player => player.Team).OrderBy(player => player.Name).ToList();
        ApplyFilters();
    }

    private void FiltersChanged(object sender, RoutedEventArgs e)
    {
        if (PlayersGrid is not null && StatusText is not null) ApplyFilters();
    }

    private void ApplyFilters()
    {
        var query = SearchBox.Text.Trim();
        var teamId = (TeamFilter.SelectedItem as Team)?.Id ?? 0;
        var visible = _players.Where(player =>
            (teamId == 0 || player.TeamId == teamId) &&
            (player.Name.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
             player.Position.Contains(query, StringComparison.CurrentCultureIgnoreCase))).ToList();

        PlayersGrid.ItemsSource = visible;
        ClearEditor();
        StatusText.Text = $"Игроков: {visible.Count}";
    }

    private void PlayerSelected(object sender, SelectionChangedEventArgs e)
    {
        if (PlayersGrid.SelectedItem is not Player player) return;
        _playerId = player.Id;
        NameBox.Text = player.Name;
        AgeBox.Text = player.Age.ToString();
        PositionBox.SelectedItem = PositionBox.Items.Cast<ComboBoxItem>()
            .FirstOrDefault(item => Equals(item.Content, player.Position));
        TeamBox.SelectedItem = _teams.FirstOrDefault(team => team.Id == player.TeamId);
    }

    private void NewPlayer(object sender, RoutedEventArgs e) => ClearEditor();

    private void ClearEditor()
    {
        _playerId = null;
        PlayersGrid.SelectedIndex = -1;
        NameBox.Clear();
        AgeBox.Clear();
        PositionBox.SelectedIndex = -1;
        TeamBox.SelectedIndex = -1;
    }

    private void SavePlayer(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text) || !int.TryParse(AgeBox.Text, out var age) ||
            age is < 1 or > 100 || PositionBox.SelectedItem is not ComboBoxItem position ||
            TeamBox.SelectedItem is not Team team)
        {
            MessageBox.Show(this, "Заполните ФИО, позицию и команду. Возраст должен быть от 1 до 100.");
            return;
        }

        RunDatabaseAction(() =>
        {
            using var db = new RosterContext();
            var player = _playerId is int id
                ? db.Players.Find(id) ?? throw new InvalidOperationException("Игрок уже удалён.")
                : db.Players.Add(new Player()).Entity;
            player.Name = NameBox.Text.Trim();
            player.Age = age;
            player.Position = (string)position.Content;
            player.TeamId = team.Id;
            db.SaveChanges();
            ReloadPlayers();
        });
    }

    private void DeletePlayer(object sender, RoutedEventArgs e)
    {
        if (PlayersGrid.SelectedItem is not Player player ||
            MessageBox.Show(this, $"Удалить игрока «{player.Name}»?", "Удаление", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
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

    private void ShowSummary(object sender, RoutedEventArgs e)
    {
        var teamId = (TeamFilter.SelectedItem as Team)?.Id ?? 0;
        var rows = _teams.Where(team => teamId == 0 || team.Id == teamId)
            .Select(team =>
            {
                var roster = _players.Where(player => player.TeamId == team.Id).ToList();
                var positions = roster.ToLookup(player => player.Position);
                return $"{team.Name} · тренер {team.Coach}\n" +
                    $"Вратари: {positions["Вратарь"].Count()}  |  Защитники: {positions["Защитник"].Count()}  |  " +
                    $"Полузащитники: {positions["Полузащитник"].Count()}  |  Нападающие: {positions["Нападающий"].Count()}\n" +
                    $"Всего: {roster.Count}";
            });
        var summary = string.Join("\n\n", rows);
        MessageBox.Show(this, summary.Length == 0 ? "Команды пока недоступны." : summary, "Сводка по позициям");
    }

    private void RunDatabaseAction(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex) when (ex is Microsoft.Data.SqlClient.SqlException or DbUpdateException or InvalidOperationException)
        {
            StatusText.Text = "Операция с SQL Server не выполнена";
            MessageBox.Show(this, ex.GetBaseException().Message, "SQL Server", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
