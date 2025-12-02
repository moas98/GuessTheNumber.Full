namespace Game.Logic.Models;

/// <summary>
/// Represents a game session between two players
/// </summary>
public class GameSession
{
    public string SessionId { get; set; } = string.Empty;
    public string? PhoneAlias { get; set; }
    public Player? Player1 { get; set; }
    public Player? Player2 { get; set; }
    public GameStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public string? WinnerId { get; set; }
    public List<GuessResult> GuessHistory { get; set; } = new();

    public bool IsFull => Player1 != null && Player2 != null;
    public bool IsStarted => Status == GameStatus.InProgress;
}

public class Player
{
    public string PlayerId { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string ConnectionId { get; set; } = string.Empty;
    public string SecretCode { get; set; } = string.Empty;
    public bool IsReady { get; set; }
    public bool IsConnected { get; set; } = true;
}

public enum GameStatus
{
    WaitingForPlayers,
    WaitingForCodes,
    InProgress,
    Completed,
    Abandoned
}
