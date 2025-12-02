using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using Game.Logic.Models;

namespace Game.Server.Services;

/// <summary>
/// In-memory storage for game sessions
/// </summary>
public interface ISessionManager
{
    GameSession CreateSession(Logic.Models.SessionOptions options, string connectionId);
    GameSession? GetSession(string sessionIdOrPhone);
    bool TryJoinSession(string sessionIdOrPhone, Player player);
    bool TrySubmitGuess(string sessionId, string playerId, string guess, out GuessResult? result);
    bool UpdatePlayerConnection(string sessionId, string playerId, string connectionId, bool isConnected);
    bool RemoveSession(string sessionId);
    IEnumerable<GameSession> GetAllSessions();
}

public class SessionManager : ISessionManager
{
    private readonly ConcurrentDictionary<string, GameSession> _sessions = new();
    private readonly ConcurrentDictionary<string, string> _phoneAliases = new();
    private readonly Random _random = new();

    public GameSession CreateSession(Logic.Models.SessionOptions options, string connectionId)
    {
        var sessionId = GenerateSessionId();
        
        var session = new GameSession
        {
            SessionId = sessionId,
            PhoneAlias = options.PhoneAlias,
            Status = GameStatus.WaitingForPlayers,
            CreatedAt = DateTime.UtcNow,
            Player1 = new Player
            {
                PlayerId = Guid.NewGuid().ToString(),
                DisplayName = options.DisplayName,
                ConnectionId = connectionId,
                SecretCode = options.SecretCode,
                IsReady = true,
                IsConnected = true
            }
        };

        _sessions[sessionId] = session;

        if (!string.IsNullOrEmpty(options.PhoneAlias))
        {
            _phoneAliases[options.PhoneAlias] = sessionId;
        }

        return session;
    }

    public GameSession? GetSession(string sessionIdOrPhone)
    {
        // Try direct session ID first
        if (_sessions.TryGetValue(sessionIdOrPhone, out var session))
        {
            return session;
        }

        // Try phone alias
        if (_phoneAliases.TryGetValue(sessionIdOrPhone, out var sessionId))
        {
            return _sessions.GetValueOrDefault(sessionId);
        }

        return null;
    }

    public bool TryJoinSession(string sessionIdOrPhone, Player player)
    {
        var session = GetSession(sessionIdOrPhone);
        
        if (session == null || session.IsFull)
        {
            return false;
        }

        session.Player2 = player;
        
        if (session.Player1!.IsReady && player.IsReady)
        {
            session.Status = GameStatus.InProgress;
            session.StartedAt = DateTime.UtcNow;
        }
        else
        {
            session.Status = GameStatus.WaitingForCodes;
        }

        return true;
    }

    public bool TrySubmitGuess(string sessionId, string playerId, string guess, out GuessResult? result)
    {
        result = null;

        var session = GetSession(sessionId);
        if (session == null || session.Status != GameStatus.InProgress)
        {
            return false;
        }

        // Validate guess
        if (!Logic.GameLogic.IsValidCode(guess))
        {
            return false;
        }

        // Determine who is guessing and whose code to check
        Player? guessingPlayer = null;
        Player? targetPlayer = null;

        if (session.Player1?.PlayerId == playerId)
        {
            guessingPlayer = session.Player1;
            targetPlayer = session.Player2;
        }
        else if (session.Player2?.PlayerId == playerId)
        {
            guessingPlayer = session.Player2;
            targetPlayer = session.Player1;
        }

        if (guessingPlayer == null || targetPlayer == null)
        {
            return false;
        }

        // Evaluate the guess
        var (hits, blows) = Logic.GameLogic.EvaluateGuess(targetPlayer.SecretCode, guess);
        bool isWin = hits == Logic.GameLogic.CodeLength;

        result = new GuessResult
        {
            Guess = guess,
            Hits = hits,
            Blows = blows,
            IsWin = isWin,
            Timestamp = DateTime.UtcNow,
            PlayerId = playerId
        };

        session.GuessHistory.Add(result);

        if (isWin)
        {
            session.Status = GameStatus.Completed;
            session.WinnerId = playerId;
            session.EndedAt = DateTime.UtcNow;
        }

        return true;
    }

    public bool UpdatePlayerConnection(string sessionId, string playerId, string connectionId, bool isConnected)
    {
        var session = GetSession(sessionId);
        if (session == null)
        {
            return false;
        }

        Player? player = null;
        if (session.Player1?.PlayerId == playerId)
        {
            player = session.Player1;
        }
        else if (session.Player2?.PlayerId == playerId)
        {
            player = session.Player2;
        }

        if (player != null)
        {
            player.ConnectionId = connectionId;
            player.IsConnected = isConnected;
            return true;
        }

        return false;
    }

    public bool RemoveSession(string sessionId)
    {
        if (_sessions.TryRemove(sessionId, out var session))
        {
            if (!string.IsNullOrEmpty(session.PhoneAlias))
            {
                _phoneAliases.TryRemove(session.PhoneAlias, out _);
            }
            return true;
        }
        return false;
    }

    public IEnumerable<GameSession> GetAllSessions()
    {
        return _sessions.Values;
    }

    private string GenerateSessionId()
    {
        // Generate 6-digit session ID
        return _random.Next(100000, 999999).ToString();
    }
}
