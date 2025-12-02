using System;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Logging;
using Game.Logic.Models;

namespace GuessTheNumber.Multiplayer.Services;

/// <summary>
    /// Service for managing SignalR connection and communication with the game server
    /// </summary>
    public interface ISignalRService
    {
        event EventHandler<SessionCreatedEventArgs>? SessionCreated;
        event EventHandler<PlayerJoinedEventArgs>? PlayerJoined;
        event EventHandler<GuessResultEventArgs>? GuessResultReceived;
        event EventHandler<OpponentGuessedEventArgs>? OpponentGuessed;
        event EventHandler<GameStartedEventArgs>? GameStarted;
        event EventHandler<GameEndedEventArgs>? GameEnded;
        event EventHandler<PlayerLeftEventArgs>? PlayerLeft;
        event EventHandler<ErrorEventArgs>? ErrorOccurred;
        event EventHandler<ConnectionStateEventArgs>? ConnectionStateChanged;

        Task<bool> ConnectAsync(string serverUrl);
        Task DisconnectAsync();
        Task<CreateSessionResponse> CreateSessionAsync(SessionOptions options);
        Task<JoinSessionResponse> JoinSessionAsync(string sessionIdOrPhone, string displayName, string secretCode);
        Task<SubmitGuessResponse> SubmitGuessAsync(string sessionId, string guess);
        Task LeaveSessionAsync(string sessionId);
        bool IsConnected { get; }
    }

    public class SignalRService : ISignalRService, IDisposable
    {
        private HubConnection? _hubConnection;
        private readonly ILogger<SignalRService> _logger;

        public event EventHandler<SessionCreatedEventArgs>? SessionCreated;
        public event EventHandler<PlayerJoinedEventArgs>? PlayerJoined;
        public event EventHandler<GuessResultEventArgs>? GuessResultReceived;
        public event EventHandler<OpponentGuessedEventArgs>? OpponentGuessed;
        public event EventHandler<GameStartedEventArgs>? GameStarted;
        public event EventHandler<GameEndedEventArgs>? GameEnded;
        public event EventHandler<PlayerLeftEventArgs>? PlayerLeft;
        public event EventHandler<ErrorEventArgs>? ErrorOccurred;
        public event EventHandler<ConnectionStateEventArgs>? ConnectionStateChanged;

        public bool IsConnected => _hubConnection?.State == HubConnectionState.Connected;

        public SignalRService(ILogger<SignalRService> logger)
        {
            _logger = logger;
        }

        public async Task<bool> ConnectAsync(string serverUrl)
        {
            try
            {
                if (_hubConnection != null)
                {
                    await DisconnectAsync();
                }

                _hubConnection = new HubConnectionBuilder()
                    .WithUrl($"{serverUrl}/gamehub")
                    .WithAutomaticReconnect(new[] { TimeSpan.Zero, TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(10) })
                    .Build();

                RegisterHandlers();

                _hubConnection.Reconnecting += error =>
                {
                    _logger.LogWarning("Connection lost. Reconnecting...");
                    ConnectionStateChanged?.Invoke(this, new ConnectionStateEventArgs { IsConnected = false });
                    return Task.CompletedTask;
                };

                _hubConnection.Reconnected += connectionId =>
                {
                    _logger.LogInformation("Reconnected to server");
                    ConnectionStateChanged?.Invoke(this, new ConnectionStateEventArgs { IsConnected = true });
                    return Task.CompletedTask;
                };

                _hubConnection.Closed += error =>
                {
                    _logger.LogWarning("Connection closed: {Error}", error?.Message);
                    ConnectionStateChanged?.Invoke(this, new ConnectionStateEventArgs { IsConnected = false });
                    return Task.CompletedTask;
                };

                await _hubConnection.StartAsync();
                ConnectionStateChanged?.Invoke(this, new ConnectionStateEventArgs { IsConnected = true });

                _logger.LogInformation("Connected to SignalR hub at {ServerUrl}", serverUrl);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to connect to SignalR hub");
                ErrorOccurred?.Invoke(this, new ErrorEventArgs { Message = "Failed to connect to server" });
                return false;
            }
        }

        private void RegisterHandlers()
        {
            if (_hubConnection == null) return;

            _hubConnection.On<object>("OnPlayerJoined", data =>
            {
                _logger.LogInformation("Player joined: {Data}", data);
                PlayerJoined?.Invoke(this, new PlayerJoinedEventArgs { Data = data });
            });

            _hubConnection.On<GuessResult>("OnGuessResult", result =>
            {
                _logger.LogInformation("Guess result received: Hits={Hits}, Blows={Blows}", result.Hits, result.Blows);
                GuessResultReceived?.Invoke(this, new GuessResultEventArgs { Result = result });
            });

            _hubConnection.On<object>("OnOpponentGuessed", data =>
            {
                _logger.LogInformation("Opponent made a guess");
                OpponentGuessed?.Invoke(this, new OpponentGuessedEventArgs { Data = data });
            });

            _hubConnection.On<object>("OnGameStarted", data =>
            {
                _logger.LogInformation("Game started");
                GameStarted?.Invoke(this, new GameStartedEventArgs { Data = data });
            });

            _hubConnection.On<object>("OnGameEnded", data =>
            {
                _logger.LogInformation("Game ended");
                GameEnded?.Invoke(this, new GameEndedEventArgs { Data = data });
            });

            _hubConnection.On<object>("OnPlayerLeft", data =>
            {
                _logger.LogInformation("Player left");
                PlayerLeft?.Invoke(this, new PlayerLeftEventArgs { Data = data });
            });
        }

        public async Task<CreateSessionResponse> CreateSessionAsync(SessionOptions options)
        {
            try
            {
                if (_hubConnection == null || !IsConnected)
                {
                    return new CreateSessionResponse { Success = false, Error = "Not connected to server" };
                }

                var result = await _hubConnection.InvokeAsync<JsonElement>("CreateSession", options);
                
                var success = result.GetProperty("success").GetBoolean();
                
                return new CreateSessionResponse
                {
                    Success = success,
                    SessionId = success ? result.GetProperty("sessionId").GetString() : null,
                    PlayerId = success ? result.GetProperty("playerId").GetString() : null,
                    DisplayName = success ? result.GetProperty("displayName").GetString() : null,
                    Error = success ? null : (result.TryGetProperty("error", out var errorProp) ? errorProp.GetString() : "Unknown error")
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create session");
                return new CreateSessionResponse { Success = false, Error = ex.Message };
            }
        }

        public async Task<JoinSessionResponse> JoinSessionAsync(string sessionIdOrPhone, string displayName, string secretCode)
        {
            try
            {
                if (_hubConnection == null || !IsConnected)
                {
                    return new JoinSessionResponse { Success = false, Error = "Not connected to server" };
                }

                var result = await _hubConnection.InvokeAsync<JsonElement>("JoinSession", sessionIdOrPhone, displayName, secretCode);

                var success = result.GetProperty("success").GetBoolean();

                return new JoinSessionResponse
                {
                    Success = success,
                    SessionId = success ? result.GetProperty("sessionId").GetString() : null,
                    PlayerId = success ? result.GetProperty("playerId").GetString() : null,
                    DisplayName = success ? result.GetProperty("displayName").GetString() : null,
                    OpponentName = success ? result.GetProperty("opponentName").GetString() : null,
                    Error = success ? null : (result.TryGetProperty("error", out var errorProp) ? errorProp.GetString() : "Unknown error")
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to join session");
                return new JoinSessionResponse { Success = false, Error = ex.Message };
            }
        }

        public async Task<SubmitGuessResponse> SubmitGuessAsync(string sessionId, string guess)
        {
            try
            {
                if (_hubConnection == null || !IsConnected)
                {
                    return new SubmitGuessResponse { Success = false, Error = "Not connected to server" };
                }

                var result = await _hubConnection.InvokeAsync<JsonElement>("SubmitGuess", sessionId, guess);

                var success = result.GetProperty("success").GetBoolean();

                GuessResult? guessResult = null;
                if (success && result.TryGetProperty("result", out var resultProp))
                {
                    guessResult = JsonSerializer.Deserialize<GuessResult>(resultProp.GetRawText());
                }

                return new SubmitGuessResponse
                {
                    Success = success,
                    Result = guessResult,
                    Error = success ? null : (result.TryGetProperty("error", out var errorProp) ? errorProp.GetString() : "Unknown error")
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to submit guess");
                return new SubmitGuessResponse { Success = false, Error = ex.Message };
            }
        }

        public async Task LeaveSessionAsync(string sessionId)
        {
            try
            {
                if (_hubConnection == null || !IsConnected)
                {
                    return;
                }

                await _hubConnection.InvokeAsync("LeaveSession", sessionId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to leave session");
            }
        }

        public async Task DisconnectAsync()
        {
            try
            {
                if (_hubConnection != null)
                {
                    await _hubConnection.StopAsync();
                    await _hubConnection.DisposeAsync();
                    _hubConnection = null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error disconnecting from SignalR hub");
            }
        }

        public void Dispose()
        {
            DisconnectAsync().GetAwaiter().GetResult();
        }
    }

    // Event args classes
    public class SessionCreatedEventArgs : EventArgs
    {
        public required string SessionId { get; set; }
        public required string PlayerId { get; set; }
    }

    public class PlayerJoinedEventArgs : EventArgs
    {
        public required object Data { get; set; }
    }

    public class GuessResultEventArgs : EventArgs
    {
        public required GuessResult Result { get; set; }
    }

    public class OpponentGuessedEventArgs : EventArgs
    {
        public required object Data { get; set; }
    }

    public class GameStartedEventArgs : EventArgs
    {
        public required object Data { get; set; }
    }

    public class GameEndedEventArgs : EventArgs
    {
        public required object Data { get; set; }
    }

    public class PlayerLeftEventArgs : EventArgs
    {
        public required object Data { get; set; }
    }

    public class ErrorEventArgs : EventArgs
    {
        public required string Message { get; set; }
    }

    public class ConnectionStateEventArgs : EventArgs
    {
        public required bool IsConnected { get; set; }
    }

    // Response classes
    public class CreateSessionResponse
    {
        public bool Success { get; set; }
        public string? SessionId { get; set; }
        public string? PlayerId { get; set; }
        public string? DisplayName { get; set; }
        public string? Error { get; set; }
    }

    public class JoinSessionResponse
    {
        public bool Success { get; set; }
        public string? SessionId { get; set; }
        public string? PlayerId { get; set; }
        public string? DisplayName { get; set; }
        public string? OpponentName { get; set; }
        public string? Error { get; set; }
    }

    public class SubmitGuessResponse
    {
        public bool Success { get; set; }
        public GuessResult? Result { get; set; }
        public string? Error { get; set; }
    }
