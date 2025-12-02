using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Game.Logic.Models;
using GuessTheNumber.Multiplayer.Services;
using System.Text.Json;

namespace GuessTheNumber.Multiplayer.ViewModels;

public partial class GameViewModel : ObservableObject
{
    private readonly ISignalRService _signalRService;
    private readonly IGameService _gameService;
    private readonly ILogger<GameViewModel> _logger;

    [ObservableProperty]
    private string _currentGuess = string.Empty;

    [ObservableProperty]
    private ObservableCollection<GuessResult> _guessHistory = new();

    [ObservableProperty]
    private bool _isSubmitting;

    [ObservableProperty]
    private bool _isGameOver;

    [ObservableProperty]
    private string? _resultMessage;

    [ObservableProperty]
    private string? _playerName;

    [ObservableProperty]
    private string? _opponentName;

    [ObservableProperty]
    private bool _opponentIsThinking;

    public GameViewModel(
        ISignalRService signalRService,
        IGameService gameService,
        ILogger<GameViewModel> logger)
    {
        _signalRService = signalRService;
        _gameService = gameService;
        _logger = logger;

        _signalRService.GuessResultReceived += OnGuessResultReceived;
        _signalRService.OpponentGuessed += OnOpponentGuessed;
        _signalRService.GameEnded += OnGameEnded;
        _signalRService.PlayerLeft += OnPlayerLeft;
    }

    public void Initialize()
    {
        PlayerName = _gameService.PlayerName;
        OpponentName = _gameService.OpponentName;
        GuessHistory.Clear();
        IsGameOver = false;
        ResultMessage = null;
        CurrentGuess = string.Empty;
    }

    [RelayCommand]
    private void AddDigit(string digit)
    {
        if (CurrentGuess.Length < 4)
        {
            CurrentGuess += digit;
        }
    }

    [RelayCommand]
    private void DeleteDigit()
    {
        if (CurrentGuess.Length > 0)
        {
            CurrentGuess = CurrentGuess[..^1];
        }
    }

    [RelayCommand]
    private void ClearGuess()
    {
        CurrentGuess = string.Empty;
    }

    [RelayCommand]
    private async Task SubmitGuess()
    {
        if (string.IsNullOrWhiteSpace(CurrentGuess) || CurrentGuess.Length != 4)
        {
            await Shell.Current.DisplayAlert("Invalid Guess", "Please enter exactly 4 digits", "OK");
            return;
        }

        if (IsGameOver)
        {
            return;
        }

        IsSubmitting = true;

        try
        {
            var response = await _signalRService.SubmitGuessAsync(_gameService.CurrentSessionId!, CurrentGuess);

            if (response.Success)
            {
                // Result will be received via event
                CurrentGuess = string.Empty;
            }
            else
            {
                await Shell.Current.DisplayAlert("Error", response.Error ?? "Failed to submit guess", "OK");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to submit guess");
            await Shell.Current.DisplayAlert("Error", $"Failed to submit guess: {ex.Message}", "OK");
        }
        finally
        {
            IsSubmitting = false;
        }
    }

    private async void OnGuessResultReceived(object? sender, GuessResultEventArgs e)
    {
        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            _gameService.AddGuessResult(e.Result);
            GuessHistory.Insert(0, e.Result);

            if (e.Result.IsWin)
            {
                IsGameOver = true;
                ResultMessage = "You Won!";
            }
        });
    }

    private async void OnOpponentGuessed(object? sender, OpponentGuessedEventArgs e)
    {
        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            OpponentIsThinking = true;
            
            // Reset after a short delay for visual feedback
            Task.Delay(2000).ContinueWith(_ =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    OpponentIsThinking = false;
                });
            });
        });
    }

    private async void OnGameEnded(object? sender, GameEndedEventArgs e)
    {
        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            try
            {
                string winnerId = string.Empty;
                string winnerName = string.Empty;
                
                // Handle both JsonElement and anonymous object types
                if (e.Data is JsonElement jsonElement)
                {
                    winnerId = jsonElement.GetProperty("winnerId").GetString() ?? string.Empty;
                    winnerName = jsonElement.GetProperty("winnerName").GetString() ?? "Unknown";
                }
                else
                {
                    dynamic data = e.Data;
                    winnerId = data.winnerId;
                    winnerName = data.winnerName;
                }

                IsGameOver = true;

                if (winnerId == _gameService.CurrentPlayerId)
                {
                    ResultMessage = "You Won!";
                    await Shell.Current.DisplayAlert("Victory!", $"Congratulations! You guessed the code!", "Awesome");
                }
                else
                {
                    ResultMessage = $"{winnerName} Won";
                    await Shell.Current.DisplayAlert("Game Over", $"{winnerName} guessed your code first!", "OK");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling GameEnded event");
                IsGameOver = true;
                ResultMessage = "Game Over";
                await Shell.Current.DisplayAlert("Game Over", "The game has ended", "OK");
            }
        });
    }

    private async void OnPlayerLeft(object? sender, PlayerLeftEventArgs e)
    {
        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            IsGameOver = true;
            ResultMessage = "Opponent Left";
            await Shell.Current.DisplayAlert("Game Ended", "Your opponent has left the game", "OK");
        });
    }

    [RelayCommand]
    private async Task LeaveGame()
    {
        var confirm = await Shell.Current.DisplayAlert("Leave Game?", 
            "Are you sure you want to leave this game?", "Yes", "No");

        if (confirm)
        {
            try
            {
                await _signalRService.LeaveSessionAsync(_gameService.CurrentSessionId!);
                _gameService.ClearSession();
                
                // Navigate back using the navigation stack
                await Shell.Current.Navigation.PopToRootAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error leaving game");
                // Try to navigate back anyway
                await Shell.Current.Navigation.PopToRootAsync();
            }
        }
    }

    [RelayCommand]
    private async Task Rematch()
    {
        await Shell.Current.DisplayAlert("Rematch", "Rematch feature coming soon!", "OK");
        // TODO: Implement rematch functionality
    }
}
