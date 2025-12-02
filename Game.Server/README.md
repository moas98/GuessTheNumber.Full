# Game Server

ASP.NET Core SignalR server for the multiplayer 4-digit guessing game.

## ?? Quick Start

```bash
dotnet run
```

Server will start on:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001

## ?? SignalR Hub

### Hub Methods

#### CreateSession
Creates a new game session.

**Request:**
```json
{
  "displayName": "Player1",
  "secretCode": "1234",
  "phoneAlias": "+1234567890"  // optional
}
```

**Response:**
```json
{
  "success": true,
  "sessionId": "123456",
  "playerId": "guid",
  "displayName": "Player1"
}
```

#### JoinSession
Joins an existing session.

**Parameters:**
- `sessionIdOrPhone`: Session ID or phone alias
- `displayName`: Player's display name
- `secretCode`: Player's secret 4-digit code

**Response:**
```json
{
  "success": true,
  "sessionId": "123456",
  "playerId": "guid",
  "displayName": "Player2",
  "opponentName": "Player1"
}
```

#### SubmitGuess
Submits a guess for the game.

**Parameters:**
- `sessionId`: Current session ID
- `guess`: 4-digit guess

**Response:**
```json
{
  "success": true,
  "result": {
    "guess": "1234",
    "hits": 2,
    "blows": 1,
    "isWin": false,
    "timestamp": "2024-01-01T00:00:00Z",
    "playerId": "guid"
  }
}
```

#### LeaveSession
Leaves the current session.

**Parameters:**
- `sessionId`: Session ID to leave

### Client Events

#### OnPlayerJoined
Fired when a player joins the session.

```json
{
  "playerId": "guid",
  "displayName": "Player2",
  "isReady": true
}
```

#### OnGameStarted
Fired when both players are ready and game starts.

```json
{
  "sessionId": "123456",
  "startedAt": "2024-01-01T00:00:00Z"
}
```

#### OnGuessResult
Fired when receiving result of your guess.

```json
{
  "guess": "1234",
  "hits": 2,
  "blows": 1,
  "isWin": false,
  "timestamp": "2024-01-01T00:00:00Z"
}
```

#### OnOpponentGuessed
Fired when opponent makes a guess.

```json
{
  "playerId": "guid",
  "timestamp": "2024-01-01T00:00:00Z"
}
```

#### OnGameEnded
Fired when game ends.

```json
{
  "winnerId": "guid",
  "winnerName": "Player1",
  "endedAt": "2024-01-01T00:00:00Z",
  "totalGuesses": 10
}
```

#### OnPlayerLeft
Fired when a player leaves.

```json
{
  "playerId": "guid"
}
```

## ?? Configuration

### appsettings.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore.SignalR": "Debug"
    }
  },
  "Kestrel": {
    "Endpoints": {
      "Http": { "Url": "http://0.0.0.0:5000" },
      "Https": { "Url": "https://0.0.0.0:5001" }
    }
  }
}
```

## ?? Docker

### Build

```bash
docker build -t game-server .
```

### Run

```bash
docker run -p 5000:5000 -p 5001:5001 game-server
```

## ?? Production Setup

### Enable HTTPS

1. Generate certificate:
```bash
dotnet dev-certs https --trust
```

2. Configure certificate in appsettings.Production.json:
```json
{
  "Kestrel": {
    "Endpoints": {
      "Https": {
        "Url": "https://0.0.0.0:443",
        "Certificate": {
          "Path": "/path/to/cert.pfx",
          "Password": "password"
        }
      }
    }
  }
}
```

### CORS Configuration

For production, update CORS policy in `Program.cs`:

```csharp
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("https://yourdomain.com")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});
```

## ?? Monitoring

### Health Check

```bash
curl http://localhost:5000/
```

Expected response: `Game Server is running. Connect to /gamehub for SignalR.`

### Logs

Logs are written to console by default. Configure file logging in `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    },
    "File": {
      "Path": "logs/server-.log",
      "RollingInterval": "Day"
    }
  }
}
```

## ?? Testing

### Manual Testing with SignalR Client

```bash
dotnet tool install -g Microsoft.dotnet-httprepl
httprepl http://localhost:5000
```

### Load Testing

Use SignalR Load Testing tools or custom scripts.

## ?? Deployment

### Azure App Service

```bash
az webapp up --name your-game-server --runtime "DOTNET:9.0"
```

### AWS Elastic Beanstalk

```bash
eb init -p "64bit Amazon Linux 2 v2.5.0 running .NET Core" -r us-east-1
eb create game-server-env
eb deploy
```

## ?? API Documentation

Full API documentation available at `/swagger` when running in Development mode.

Enable Swagger in production (optional):

```csharp
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

## ?? Security Best Practices

1. **Always use HTTPS in production**
2. **Implement rate limiting** for hub methods
3. **Add authentication** for production environments
4. **Validate all inputs** server-side
5. **Monitor for abuse** (excessive sessions, spam)
6. **Set up firewall rules**
7. **Regular security updates**

## ?? Troubleshooting

### Connection Issues

- Check firewall rules
- Verify CORS settings
- Ensure correct URL protocol (ws:// or wss://)
- Check server logs

### Performance Issues

- Monitor active sessions count
- Implement session cleanup
- Consider Redis for distributed sessions
- Scale horizontally with Azure SignalR Service

## ?? Support

For server-related issues, check:
- Application logs
- Event logs (Windows)
- systemd logs (Linux)
- Container logs (Docker)
