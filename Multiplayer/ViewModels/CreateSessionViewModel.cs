using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Game.Logic.Models;
using GuessTheNumber.Multiplayer.Services;
using System.Text.Json;

namespace GuessTheNumber.Multiplayer.ViewModels;

public partial class CreateSessionViewModel : ObservableObject
{
    private readonly ISignalRService _signalRService;
    private readonly IGameService _gameService;
    private readonly ILogger<CreateSessionViewModel> _logger;

    [ObservableProperty]
    private string _displayName = string.Empty;

    [ObservableProperty]
    private string _secretCode = string.Empty;

    [ObservableProperty]
    private string? _phoneAlias;

    [ObservableProperty]
    private bool _isCreating;

    [ObservableProperty]
    private bool _isWaitingForOpponent;

    [ObservableProperty]
    private string? _sessionId;

    public CreateSessionViewModel(
        ISignalRService signalRService, 
        IGameService gameService,
        ILogger<CreateSessionViewModel> logger)
    {
        _signalRService = signalRService;
        _gameService = gameService;
        _logger = logger;

        _signalRService.PlayerJoined += OnPlayerJoined;
        _signalRService.GameStarted += OnGameStarted;
    }

    [RelayCommand]
    private async Task CreateSession()
    {
        if (string.IsNullOrWhiteSpace(DisplayName))
        {
            await Shell.Current.DisplayAlert("Error", "Please enter your display name", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(SecretCode) || SecretCode.Length != 4 || !SecretCode.All(char.IsDigit))
        {
            await Shell.Current.DisplayAlert("Error", "Secret code must be exactly 4 digits", "OK");
            return;
        }

        IsCreating = true;

        try
        {
            var options = new SessionOptions
            {
                DisplayName = DisplayName,
                SecretCode = SecretCode,
                PhoneAlias = string.IsNullOrWhiteSpace(PhoneAlias) ? null : PhoneAlias
            };

            var response = await _signalRService.CreateSessionAsync(options);

            if (response.Success)
            {
                SessionId = response.SessionId;
                _gameService.InitializeSession(response.SessionId!, response.PlayerId!, response.DisplayName!);
                
                IsWaitingForOpponent = true;
                
                await Shell.Current.DisplayAlert("Session Created", 
                    $"Session ID: {SessionId}\n\nWaiting for opponent to join...", "OK");
            }
            else
            {
                await Shell.Current.DisplayAlert("Error", response.Error ?? "Failed to create session", "OK");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create session");
            await Shell.Current.DisplayAlert("Error", $"Failed to create session: {ex.Message}", "OK");
        }
        finally
        {
            IsCreating = false;
        }
    }

    [RelayCommand]
    private void GenerateRandomCode()
    {
        SecretCode = Game.Logic.GameLogic.GenerateRandomCode();
    }

    [RelayCommand]
    private async Task CopySessionId()
    {
        if (!string.IsNullOrEmpty(SessionId))
        {
            await Clipboard.Default.SetTextAsync(SessionId);
            await Shell.Current.DisplayAlert("Copied", "Session ID copied to clipboard", "OK");
        }
    }

    private async void OnPlayerJoined(object? sender, PlayerJoinedEventArgs e)
    {
        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            try
            {
                string opponentName = string.Empty;
                
                // Handle both JsonElement and anonymous object types
                if (e.Data is JsonElement jsonElement)
                {
                    opponentName = jsonElement.GetProperty("displayName").GetString() ?? "Unknown";
                }
                else
                {
                    dynamic data = e.Data;
                    opponentName = data.displayName;
                }
                
                _gameService.SetOpponentName(opponentName);
                
                await Shell.Current.DisplayAlert("Opponent Joined", 
                    $"{opponentName} has joined the game!", "OK");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling PlayerJoined event");
                await Shell.Current.DisplayAlert("Opponent Joined", 
                    "An opponent has joined the game!", "OK");
            }
        });
    }

    private async void OnGameStarted(object? sender, GameStartedEventArgs e)
    {
        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            try
            {
                // Use relative routing instead of absolute routing
                await Shell.Current.GoToAsync(nameof(GuessTheNumber.Multiplayer.Views.GamePage));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to navigate to GamePage");
                await Shell.Current.DisplayAlert("Error", "Failed to start game", "OK");
            }
        });
    }

    [RelayCommand]
    private async Task Cancel()
    {
        if (!string.IsNullOrEmpty(SessionId))
        {
            await _signalRService.LeaveSessionAsync(SessionId);
        }
        
        await Shell.Current.GoToAsync("..");
    }
}
