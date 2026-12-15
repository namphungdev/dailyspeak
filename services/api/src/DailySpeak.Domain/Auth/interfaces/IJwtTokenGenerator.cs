using DailySpeak.Domain.Entities;

namespace DailySpeak.Domain.Auth.interfaces
{
    public interface IJwtTokenGenerator
    {
        public string GenerateToken(User user);
        public string GenerateRefreshToken(User user);
    }
}
