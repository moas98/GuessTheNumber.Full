using Game.Logic;
using Game.Logic.Models;

namespace GuessTheNumber.Multiplayer.Services;

/// <summary>
/// Service for managing game state and logic on the client side
/// </summary>
public interface IGameService
{
    string? CurrentSessionId { get; }
    string? CurrentPlayerId { get; }
    string? PlayerName { get; }
    string? OpponentName { get; }
    List<GuessResult> GuessHistory { get; }
    
    void InitializeSession(string sessionId, string playerId, string playerName, string? opponentName = null);
    void SetOpponentName(string opponentName);
    void AddGuessResult(GuessResult result);
    void ClearSession();
    bool ValidateGuess(string guess);
    string FormatGuess(string guess);
}

public class GameService : IGameService
{
    public string? CurrentSessionId { get; private set; }
    public string? CurrentPlayerId { get; private set; }
    public string? PlayerName { get; private set; }
    public string? OpponentName { get; private set; }
    public List<GuessResult> GuessHistory { get; private set; } = new();

    public void InitializeSession(string sessionId, string playerId, string playerName, string? opponentName = null)
    {
        CurrentSessionId = sessionId;
        CurrentPlayerId = playerId;
        PlayerName = playerName;
        OpponentName = opponentName;
        GuessHistory.Clear();
    }

    public void SetOpponentName(string opponentName)
    {
        OpponentName = opponentName;
    }

    public void AddGuessResult(GuessResult result)
    {
        GuessHistory.Add(result);
    }

    public void ClearSession()
    {
        CurrentSessionId = null;
        CurrentPlayerId = null;
        PlayerName = null;
        OpponentName = null;
        GuessHistory.Clear();
    }

    public bool ValidateGuess(string guess)
    {
        return GameLogic.IsValidCode(guess);
    }

    public string FormatGuess(string guess)
    {
        return GameLogic.FormatCode(guess);
    }
}
