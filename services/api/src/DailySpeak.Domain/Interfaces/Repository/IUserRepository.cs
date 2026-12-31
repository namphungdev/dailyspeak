using DailySpeak.Domain.Entities;

namespace DailySpeak.Domain.Interfaces.Repository;

public interface IUserRepository
{
    Task<User> GetByUserNameAsync(string userName);
    Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);
    Task<User> AddAsync(User entity);
    Task<User[]> GetAllAsync();
    Task<User> GetByIdAsync(string id);
    Task<bool> UpdateAsync(User entity);
    Task<bool> DeleteAsync(string id);
}
