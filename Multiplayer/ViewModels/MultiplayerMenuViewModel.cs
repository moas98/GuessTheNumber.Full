using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using GuessTheNumber.Multiplayer.Services;

namespace GuessTheNumber.Multiplayer.ViewModels;

public partial class MultiplayerMenuViewModel : ObservableObject
{
    private readonly ISignalRService _signalRService;
    private readonly ILogger<MultiplayerMenuViewModel> _logger;

    [ObservableProperty]
    private bool _isConnecting;

    [ObservableProperty]
    private bool _isConnected;

    [ObservableProperty]
    private string _serverUrl = "https://localhost:5001"; // Android emulator localhost

    public MultiplayerMenuViewModel(ISignalRService signalRService, ILogger<MultiplayerMenuViewModel> logger)
    {
        try
        {
            _signalRService = signalRService ?? throw new ArgumentNullException(nameof(signalRService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            _logger.LogInformation("MultiplayerMenuViewModel initialized");

            _signalRService.ConnectionStateChanged += OnConnectionStateChanged;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error initializing MultiplayerMenuViewModel: {ex.Message}");
            logger?.LogError(ex, "Failed to initialize MultiplayerMenuViewModel");
            throw;
        }
    }

    private void OnConnectionStateChanged(object? sender, ConnectionStateEventArgs e)
    {
        IsConnected = e.IsConnected;
        IsConnecting = false;
    }

    [RelayCommand]
    private async Task ConnectToServer()
    {
        if (string.IsNullOrWhiteSpace(ServerUrl))
        {
            await Shell.Current.DisplayAlert("Error", "Please enter a server URL", "OK");
            return;
        }

        IsConnecting = true;

        try
        {
            var connected = await _signalRService.ConnectAsync(ServerUrl);
            
            if (connected)
            {
                IsConnected = true;
            }
            else
            {
                await Shell.Current.DisplayAlert("Connection Failed", "Could not connect to server", "OK");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to connect");
            await Shell.Current.DisplayAlert("Error", $"Connection failed: {ex.Message}", "OK");
        }
        finally
        {
            IsConnecting = false;
        }
    }

    [RelayCommand]
    private async Task CreateSession()
    {
        if (!IsConnected)
        {
            await Shell.Current.DisplayAlert("Not Connected", "Please connect to server first", "OK");
            return;
        }

        await Shell.Current.GoToAsync("CreateSessionPage");
    }

    [RelayCommand]
    private async Task JoinSession()
    {
        if (!IsConnected)
        {
            await Shell.Current.DisplayAlert("Not Connected", "Please connect to server first", "OK");
            return;
        }

        await Shell.Current.GoToAsync("JoinSessionPage");
    }
}
