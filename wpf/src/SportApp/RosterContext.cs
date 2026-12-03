using ExamInfrastructure;
using Microsoft.EntityFrameworkCore;

namespace Roster;

internal sealed class Team
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Coach { get; set; } = "";
}

internal sealed class Player
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Age { get; set; }
    public string Position { get; set; } = "";
    public int TeamId { get; set; }
    public Team Team { get; set; } = null!;
}

internal sealed class RosterContext : DbContext
{
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Player> Players => Set<Player>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(SqlServerConnection.ForDatabase("SportAlibekov"));
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Team>().Property(team => team.Name).HasMaxLength(50);
        model.Entity<Team>().Property(team => team.Coach).HasMaxLength(50);
        model.Entity<Player>().Property(player => player.Name).HasMaxLength(50);
        model.Entity<Player>().Property(player => player.Position).HasMaxLength(30);
        model.Entity<Player>().HasOne(player => player.Team).WithMany().OnDelete(DeleteBehavior.Restrict);
        model.Entity<Team>().HasData(
            new Team { Id = 1, Name = "Горизонт", Coach = "Рустам Ибрагимов" },
            new Team { Id = 2, Name = "Факел", Coach = "Тимур Арсланов" },
            new Team { Id = 3, Name = "Восток", Coach = "Азат Амиров" });
        model.Entity<Player>().HasData(
            new { Id = 1, Name = "Эмиль Галеев", Age = 22, Position = "Вратарь", TeamId = 1 },
            new { Id = 2, Name = "Дамир Юсупов", Age = 24, Position = "Защитник", TeamId = 1 },
            new { Id = 3, Name = "Ильдар Сафин", Age = 25, Position = "Защитник", TeamId = 1 },
            new { Id = 4, Name = "Карим Хасанов", Age = 19, Position = "Нападающий", TeamId = 2 },
            new { Id = 5, Name = "Булат Ахметов", Age = 21, Position = "Полузащитник", TeamId = 2 },
            new { Id = 6, Name = "Ринат Нуриев", Age = 27, Position = "Вратарь", TeamId = 3 });
    }
}
