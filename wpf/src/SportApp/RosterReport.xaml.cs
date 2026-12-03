using System.IO;
using System.Windows;
using System.Windows.Controls;
using ClosedXML.Excel;
using Microsoft.Win32;

namespace Roster;

public partial class RosterReport : Page
{
    private readonly IReadOnlyList<Team> _teams;
    private readonly IReadOnlyList<Player> _players;
    private IReadOnlyList<ReportRow> _rows = [];

    internal RosterReport(IReadOnlyList<Team> teams, IReadOnlyList<Player> players, int teamId)
    {
        _teams = teams;
        _players = players;
        InitializeComponent();
        TeamBox.ItemsSource = new[] { new Team { Name = "Все команды" } }.Concat(teams);
        TeamBox.SelectedValue = teamId;
    }

    private void RefreshReport(object sender, RoutedEventArgs e)
    {
        if (TeamBox.SelectedValue is not int teamId) return;

        var players = _players.Where(player => teamId == 0 || player.TeamId == teamId)
            .OrderBy(player => player.Name).ToList();
        var average = players.Count == 0 ? 0 : players.Average(player => player.Age);
        _rows = players.Select(player => new ReportRow(player.Name, player.Age, player.Position,
            player.Team.Name, Math.Round(player.Age - average, 2))).ToList();

        ReportGrid.ItemsSource = _rows;
        AverageText.Text = players.Count == 0 ? "Игроков нет" : $"Средний возраст: {average:F2}";
    }

    private void Export(object sender, RoutedEventArgs e)
    {
        if (_rows.Count == 0)
        {
            MessageBox.Show(Window.GetWindow(this), "Нет игроков для выгрузки.");
            return;
        }

        var dialog = new SaveFileDialog { Filter = "Книга Excel (*.xlsx)|*.xlsx", FileName = "Отчёт_по_возрасту.xlsx" };
        if (dialog.ShowDialog(Window.GetWindow(this)) != true) return;

        try
        {
            using var book = new XLWorkbook();
            var sheet = book.Worksheets.Add("Возраст");
            var headers = new[] { "Игрок", "Возраст", "Позиция", "Команда", "Отклонение" };
            for (var index = 0; index < headers.Length; index++) sheet.Cell(1, index + 1).Value = headers[index];
            for (var index = 0; index < _rows.Count; index++)
            {
                var player = _rows[index];
                var row = index + 2;
                sheet.Cell(row, 1).Value = player.Name;
                sheet.Cell(row, 2).Value = player.Age;
                sheet.Cell(row, 3).Value = player.Position;
                sheet.Cell(row, 4).Value = player.Team;
                sheet.Cell(row, 5).Value = player.Deviation;
            }

            sheet.Row(1).Style.Font.Bold = true;
            sheet.Column(5).Style.NumberFormat.Format = "0.00";
            sheet.Columns().AdjustToContents();
            book.SaveAs(dialog.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(Window.GetWindow(this), $"Не удалось сохранить Excel.\n{ex.Message}");
        }
    }

    private void ShowSummary(object sender, RoutedEventArgs e)
    {
        var teamId = (TeamBox.SelectedValue as int?) ?? 0;
        var rows = _teams.Where(team => teamId == 0 || team.Id == teamId)
            .Select(team =>
            {
                var positions = _players.Where(player => player.TeamId == team.Id).ToLookup(player => player.Position);
                return $"{team.Name} · тренер {team.Coach}\n" +
                    $"Вратари: {positions["Вратарь"].Count()}  |  Защитники: {positions["Защитник"].Count()}  |  " +
                    $"Полузащитники: {positions["Полузащитник"].Count()}  |  Нападающие: {positions["Нападающий"].Count()}";
            });
        MessageBox.Show(Window.GetWindow(this), string.Join("\n\n", rows), "Сводка по позициям");
    }

    public sealed record ReportRow(string Name, int Age, string Position, string Team, double Deviation);
}
