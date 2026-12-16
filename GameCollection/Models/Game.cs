using SQLite;

namespace GameCollection.Models;

[Table("Game")]
public class Game
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Title { get; set; } = string.Empty;

    [NotNull]
    public string Genre { get; set; } = string.Empty;

    public int Rating { get; set; }

    public bool IsCompleted { get; set; }
}
