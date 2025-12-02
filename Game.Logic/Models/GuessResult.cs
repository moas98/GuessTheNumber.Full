namespace Game.Logic.Models;

/// <summary>
/// Represents the result of a guess attempt
/// </summary>
public class GuessResult
{
    public string Guess { get; set; } = string.Empty;
    public int Hits { get; set; }
    public int Blows { get; set; }
    public bool IsWin { get; set; }
    public DateTime Timestamp { get; set; }
    public string PlayerId { get; set; } = string.Empty;
}
