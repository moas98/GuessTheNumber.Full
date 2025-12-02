using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Game.Logic.Models;
using Game.Server.Services;

namespace Game.Server.Hubs;

/// <summary>
/// SignalR hub for managing game sessions and communication between players
/// </summary>
public class GameHub : Hub
{
    private readonly ISessionManager _sessionManager;
    private readonly ILogger<GameHub> _logger;

    public GameHub(ISessionManager sessionManager, ILogger<GameHub> logger)
    {
        _sessionManager = sessionManager;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new game session
    /// </summary>
    public async Task<object> CreateSession(Logic.Models.SessionOptions options)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(options.DisplayName))
            {
                return new { success = false, error = "Display name is required" };
            }

            if (!Logic.GameLogic.IsValidCode(options.SecretCode))
            {
                return new { success = false, error = "Secret code must be exactly 4 digits" };
            }

            var session = _sessionManager.CreateSession(options, Context.ConnectionId);

            await Groups.AddToGroupAsync(Context.ConnectionId, session.SessionId);

            _logger.LogInformation("Session {SessionId} created by {DisplayName}", 
                session.SessionId, options.DisplayName);

            return new
            {
                success = true,
                sessionId = session.SessionId,
                playerId = session.Player1!.PlayerId,
                displayName = session.Player1.DisplayName
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating session");
            return new { success = false, error = "Failed to create session" };
        }
    }

    /// <summary>
    /// Joins an existing game session
    /// </summary>
    public async Task<object> JoinSession(string sessionIdOrPhone, string displayName, string secretCode)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(displayName))
            {
                return new { success = false, error = "Display name is required" };
            }

            if (!Logic.GameLogic.IsValidCode(secretCode))
            {
                return new { success = false, error = "Secret code must be exactly 4 digits" };
            }

            var session = _sessionManager.GetSession(sessionIdOrPhone);
            if (session == null)
            {
                return new { success = false, error = "Session not found" };
            }

            if (session.IsFull)
            {
                return new { success = false, error = "Session is full" };
            }

            var player = new Player
            {
                PlayerId = Guid.NewGuid().ToString(),
                DisplayName = displayName,
                ConnectionId = Context.ConnectionId,
                SecretCode = secretCode,
                IsReady = true,
                IsConnected = true
            };

            if (!_sessionManager.TryJoinSession(sessionIdOrPhone, player))
            {
                return new { success = false, error = "Failed to join session" };
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, session.SessionId);

            _logger.LogInformation("Player {DisplayName} joined session {SessionId}", 
                displayName, session.SessionId);

            // Notify the first player that someone joined
            await Clients.Group(session.SessionId).SendAsync("OnPlayerJoined", new
            {
                playerId = player.PlayerId,
                displayName = player.DisplayName,
                isReady = player.IsReady
            });

            // Start the game if both players are ready
            if (session.IsStarted)
            {
                await Clients.Group(session.SessionId).SendAsync("OnGameStarted", new
                {
                    sessionId = session.SessionId,
                    startedAt = session.StartedAt
                });
            }

            return new
            {
                success = true,
                sessionId = session.SessionId,
                playerId = player.PlayerId,
                displayName = player.DisplayName,
                opponentName = session.Player1!.DisplayName
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error joining session");
            return new { success = false, error = "Failed to join session" };
        }
    }

    /// <summary>
    /// Submits a guess for the current game
    /// </summary>
    public async Task<object> SubmitGuess(string sessionId, string guess)
    {
        try
        {
            var session = _sessionManager.GetSession(sessionId);
            if (session == null)
            {
                return new { success = false, error = "Session not found" };
            }

            // Find the player by connection ID
            string? playerId = null;
            if (session.Player1?.ConnectionId == Context.ConnectionId)
            {
                playerId = session.Player1.PlayerId;
            }
            else if (session.Player2?.ConnectionId == Context.ConnectionId)
            {
                playerId = session.Player2.PlayerId;
            }

            if (playerId == null)
            {
                return new { success = false, error = "Player not found in session" };
            }

            if (!_sessionManager.TrySubmitGuess(sessionId, playerId, guess, out var result))
            {
                return new { success = false, error = "Failed to submit guess" };
            }

            _logger.LogInformation("Player {PlayerId} guessed {Guess} - Hits: {Hits}, Blows: {Blows}", 
                playerId, guess, result!.Hits, result.Blows);

            // Send result to the guessing player
            await Clients.Caller.SendAsync("OnGuessResult", result);

            // Notify opponent about the guess (without showing the actual guess)
            var opponentConnectionId = session.Player1?.PlayerId == playerId 
                ? session.Player2?.ConnectionId 
                : session.Player1?.ConnectionId;

            if (opponentConnectionId != null)
            {
                await Clients.Client(opponentConnectionId).SendAsync("OnOpponentGuessed", new
                {
                    playerId = playerId,
                    timestamp = result.Timestamp
                });
            }

            // If game is won, notify both players
            if (result.IsWin)
            {
                var winner = session.Player1?.PlayerId == playerId ? session.Player1 : session.Player2;
                await Clients.Group(sessionId).SendAsync("OnGameEnded", new
                {
                    winnerId = playerId,
                    winnerName = winner?.DisplayName,
                    endedAt = session.EndedAt,
                    totalGuesses = session.GuessHistory.Count
                });
            }

            return new { success = true, result };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error submitting guess");
            return new { success = false, error = "Failed to submit guess" };
        }
    }

    /// <summary>
    /// Leaves the current session
    /// </summary>
    public async Task LeaveSession(string sessionId)
    {
        try
        {
            var session = _sessionManager.GetSession(sessionId);
            if (session == null)
            {
                return;
            }

            string? playerId = null;
            if (session.Player1?.ConnectionId == Context.ConnectionId)
            {
                playerId = session.Player1.PlayerId;
            }
            else if (session.Player2?.ConnectionId == Context.ConnectionId)
            {
                playerId = session.Player2.PlayerId;
            }

            await Groups.RemoveFromGroupAsync(Context.ConnectionId, sessionId);

            if (playerId != null)
            {
                _logger.LogInformation("Player {PlayerId} left session {SessionId}", playerId, sessionId);

                // Notify other player
                await Clients.OthersInGroup(sessionId).SendAsync("OnPlayerLeft", new
                {
                    playerId = playerId
                });

                // If game was in progress, mark it as abandoned
                if (session.Status == GameStatus.InProgress || session.Status == GameStatus.WaitingForCodes)
                {
                    session.Status = GameStatus.Abandoned;
                    session.EndedAt = DateTime.UtcNow;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error leaving session");
        }
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        try
        {
            // Find all sessions this connection is part of
            var sessions = _sessionManager.GetAllSessions()
                .Where(s => s.Player1?.ConnectionId == Context.ConnectionId 
                         || s.Player2?.ConnectionId == Context.ConnectionId);

            foreach (var session in sessions)
            {
                await LeaveSession(session.SessionId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling disconnection");
        }

        await base.OnDisconnectedAsync(exception);
    }
}
