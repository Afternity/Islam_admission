using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Media;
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
    public byte[]? Photo { get; set; }

    [NotMapped]
    public ImageSource? PhotoPreview => PlayerPhoto.Decode(Photo);
}

internal sealed class RosterContext : DbContext
{
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Player> Players => Set<Player>();

    public void Initialize()
    {
        Database.EnsureCreated();
        Database.ExecuteSqlRaw("""
            BEGIN TRANSACTION;
            DECLARE @lockResult int;
            EXEC @lockResult = sys.sp_getapplock @Resource = N'Roster.PhotoSchema', @LockMode = N'Exclusive',
                @LockOwner = N'Transaction', @LockTimeout = 5000;
            IF @lockResult < 0
            BEGIN
                ROLLBACK TRANSACTION;
                THROW 51000, 'Roster schema is locked.', 1;
            END;
            IF COL_LENGTH('dbo.Players', 'Photo') IS NULL
                ALTER TABLE dbo.Players ADD Photo varbinary(max) NULL;
            COMMIT TRANSACTION;
            """);
    }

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
