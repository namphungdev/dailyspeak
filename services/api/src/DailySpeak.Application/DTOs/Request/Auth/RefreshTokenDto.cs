namespace DailySpeak.Application.DTOs.Request.Auth;

public class RefreshTokenDto
{
    public string RefreshToken { get; set; } = string.Empty;
}

public class LogoutDto
{
    public string? RefreshToken { get; set; }
}
