using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Game.Logic.Models;
using GuessTheNumber.Multiplayer.Services;

namespace GuessTheNumber.Multiplayer.ViewModels;

public partial class JoinSessionViewModel : ObservableObject
{
    private readonly ISignalRService _signalRService;
    private readonly IGameService _gameService;
    private readonly ILogger<JoinSessionViewModel> _logger;

    [ObservableProperty]
    private string _sessionIdOrPhone = string.Empty;

    [ObservableProperty]
    private string _displayName = string.Empty;

    [ObservableProperty]
    private string _secretCode = string.Empty;

    [ObservableProperty]
    private bool _isJoining;

    public JoinSessionViewModel(
        ISignalRService signalRService,
        IGameService gameService,
        ILogger<JoinSessionViewModel> logger)
    {
        _signalRService = signalRService;
        _gameService = gameService;
        _logger = logger;

        _signalRService.GameStarted += OnGameStarted;
    }

    [RelayCommand]
    private async Task JoinSession()
    {
        if (string.IsNullOrWhiteSpace(SessionIdOrPhone))
        {
            await Shell.Current.DisplayAlert("Error", "Please enter a session ID or phone number", "OK");
            return;
        }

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

        IsJoining = true;

        try
        {
            var response = await _signalRService.JoinSessionAsync(SessionIdOrPhone, DisplayName, SecretCode);

            if (response.Success)
            {
                _gameService.InitializeSession(
                    response.SessionId!, 
                    response.PlayerId!, 
                    response.DisplayName!,
                    response.OpponentName);

                await Shell.Current.DisplayAlert("Joined", 
                    $"Joined session with {response.OpponentName}!\n\nStarting game...", "OK");

                // Game should start automatically
            }
            else
            {
                await Shell.Current.DisplayAlert("Error", response.Error ?? "Failed to join session", "OK");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to join session");
            await Shell.Current.DisplayAlert("Error", $"Failed to join session: {ex.Message}", "OK");
        }
        finally
        {
            IsJoining = false;
        }
    }

    [RelayCommand]
    private void GenerateRandomCode()
    {
        SecretCode = Game.Logic.GameLogic.GenerateRandomCode();
    }

    [RelayCommand]
    private async Task PasteSessionId()
    {
        var text = await Clipboard.Default.GetTextAsync();
        if (!string.IsNullOrEmpty(text))
        {
            SessionIdOrPhone = text;
        }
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
        await Shell.Current.GoToAsync("..");
    }
}
