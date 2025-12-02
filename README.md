# ?? Multiplayer 4-Digit Guessing Game

A professional-quality realtime multiplayer guessing game built with .NET 9, MAUI, and SignalR. Challenge your friends to guess your secret 4-digit code before you guess theirs!

## ?? Game Rules

1. **Each player picks a secret 4-digit code** (digits can repeat: 0-9)
2. **Take turns guessing** your opponent's code
3. **Get feedback** on each guess:
   - **Hit** (??): Correct digit in the correct position
   - **Blow** (??): Correct digit but in the wrong position
4. **First player to guess wins!** ??

## ?? Project Structure

```
GuessTheNumber/                # .NET MAUI Android Client
??? Multiplayer/
?   ??? Services/             # SignalR & Game services
?   ??? ViewModels/           # MVVM ViewModels
?   ??? Views/                # XAML Pages
?   ??? Converters/           # Value Converters

Game.Logic/                    # Shared Game Logic
??? Models/                    # Game models
??? GameLogic.cs              # Core game algorithms

Game.Server/                   # ASP.NET Core SignalR Server
??? Hubs/                     # SignalR GameHub
??? Services/                 # Session management
??? Program.cs                # Server startup

Game.Logic.Tests/             # Unit Tests
??? GameLogicTests.cs         # Comprehensive tests
```

## ?? Quick Start

### Prerequisites

- .NET 9 SDK
- Visual Studio 2022 17.12+ or Visual Studio Code with C# Dev Kit
- Android SDK (for MAUI Android)
- Windows 11 (for full MAUI workload) or macOS (for iOS/Mac)

### Running the Server

```bash
cd Game.Server
dotnet run
```

The server will start on:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`

### Running the MAUI Client

1. Open `GuessTheNumber.sln` in Visual Studio 2022
2. Set `GuessTheNumber` as the startup project
3. Select Android emulator or device
4. Press F5 to run

**Or via CLI:**

```bash
cd GuessTheNumber
dotnet build -f net9.0-android
dotnet run -f net9.0-android
```

### Running Tests

```bash
cd Game.Logic.Tests
dotnet test
```

## ?? How to Play

### 1. Connect to Server
- Launch the app
- Go to **Multiplayer** tab
- Enter server URL (default: `https://localhost:5001` for Android emulator)
- Click **Connect**

### 2. Create or Join Game

**To Create:**
1. Click **Create New Game**
2. Enter your display name
3. Enter your secret 4-digit code (or generate random)
4. (Optional) Add phone alias for easy joining
5. Share the Session ID with your friend

**To Join:**
1. Click **Join Game**
2. Enter Session ID (or phone alias)
3. Enter your display name
4. Enter your secret 4-digit code
5. Game starts automatically!

### 3. Play the Game
- Use the numeric keypad to enter your guess
- Submit your guess
- View feedback: Hits and Blows
- Check guess history
- Keep guessing until you crack the code!

## ??? Architecture

### Client Architecture (MAUI)
- **MVVM Pattern** with CommunityToolkit.Mvvm
- **Dependency Injection** via built-in DI container
- **SignalR Client** for realtime communication
- **Observable Collections** for reactive UI updates

### Server Architecture
- **ASP.NET Core 9.0**
- **SignalR Hub** for WebSocket communication
- **In-memory session storage** (ConcurrentDictionary)
- **RESTful Hub Methods** with async/await

### Game Logic
- **Shared library** used by both client and server
- **Pure functions** for testability
- **Handles repeated digits** correctly
- **Comprehensive validation**

## ?? Security Notes

- Phone aliases are **NOT** stored or broadcast publicly
- Secret codes are **NEVER** sent to opponents
- Server validates all inputs
- Use HTTPS in production

## ?? Features

### Client Features
- ? Modern, clean Material-like design
- ? Dark/Light theme support
- ? Numeric keypad for easy input
- ? Real-time opponent status
- ? Guess history with visual feedback
- ? Connection state management
- ? Auto-reconnection handling
- ? Animated feedback on guesses

### Server Features
- ? Session creation with numeric IDs
- ? Phone alias support
- ? Concurrent session management
- ? Automatic cleanup on disconnect
- ? Comprehensive logging
- ? CORS support for development

## ?? Testing

### Unit Tests Coverage
- ? Code validation (valid/invalid codes)
- ? Basic guess evaluation
- ? Repeated digits handling
- ? Edge cases (0000, 9999)
- ? Complex scenarios
- ? Random code generation
- ? Code formatting

**Run all tests:**
```bash
dotnet test Game.Logic.Tests/Game.Logic.Tests.csproj
```

**With coverage:**
```bash
dotnet test --collect:"XPlat Code Coverage"
```

## ?? Deployment

### Deploy Server

**Docker:**
```bash
cd Game.Server
docker build -t game-server .
docker run -p 5000:5000 -p 5001:5001 game-server
```

**Azure App Service:**
```bash
az webapp up --name your-game-server --runtime "DOTNET:9.0"
```

### Build Android APK

```bash
dotnet publish -f net9.0-android -c Release
```

APK location: `bin/Release/net9.0-android/publish/`

## ?? Configuration

### Server Configuration

Edit `appsettings.json`:

```json
{
  "Kestrel": {
    "Endpoints": {
      "Http": { "Url": "http://0.0.0.0:5000" },
      "Https": { "Url": "https://0.0.0.0:5001" }
    }
  }
}
```

### Client Configuration

Update server URL in `MultiplayerMenuViewModel.cs`:

```csharp
private string _serverUrl = "https://your-server.com";
```

**For Android Emulator:**
- Use `https://localhost:5001` for localhost
- Use actual IP for physical devices

## ?? Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Write/update tests
5. Submit a pull request

## ?? License

This project is licensed under the MIT License.

## ?? Educational Purpose

This project demonstrates:
- ? Clean Architecture principles
- ? SOLID design patterns
- ? Real-time communication with SignalR
- ? MVVM in MAUI
- ? Unit testing best practices
- ? CI/CD with GitHub Actions
- ? Cross-platform mobile development

## ?? Known Issues & Future Enhancements

### Known Issues
- Rematch feature not yet implemented
- No persistent storage (sessions lost on server restart)
- Limited to 2 players per session

### Future Enhancements
- [ ] Rematch functionality
- [ ] Spectator mode
- [ ] Tournament brackets
- [ ] Leaderboards
- [ ] Game replay
- [ ] Custom code length (3-6 digits)
- [ ] Timed challenges
- [ ] Hints system
- [ ] Achievement badges
- [ ] Chat functionality

## ?? Support

For issues, questions, or suggestions:
- Open an issue on GitHub
- Contact: [Your Email]

## ?? Credits

Built with:
- [.NET MAUI](https://dotnet.microsoft.com/apps/maui)
- [SignalR](https://dotnet.microsoft.com/apps/aspnet/signalr)
- [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet)
- [Syncfusion.Maui.Toolkit](https://www.syncfusion.com/maui-controls)

---

**Enjoy the game! May the best code-breaker win! ??**
