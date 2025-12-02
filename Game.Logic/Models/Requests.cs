namespace Game.Logic.Models;

public class SessionOptions
{
    public string? PhoneAlias { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string SecretCode { get; set; } = string.Empty;
}

public class JoinSessionRequest
{
    public string SessionIdOrPhone { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string SecretCode { get; set; } = string.Empty;
}

public class SubmitGuessRequest
{
    public string SessionId { get; set; } = string.Empty;
    public string Guess { get; set; } = string.Empty;
}
