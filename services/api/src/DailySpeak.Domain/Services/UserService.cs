using DailySpeak.Domain.Entities;
using DailySpeak.Domain.Interfaces.Repository;
using DailySpeak.Domain.Interfaces.Services;

namespace DailySpeak.Domain.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public Task<User> AddAsync(User entity)
    {
        return _userRepository.AddAsync(entity);
    }

    public Task<bool> DeleteAsync(string id)
    {
        return _userRepository.DeleteAsync(id);
    }

    public Task<User[]> GetAllAsync()
    {
        return _userRepository.GetAllAsync();
    }

    public Task<User> GetByIdAsync(string id)
    {
        return _userRepository.GetByIdAsync(id);
    }

    public Task<User> GetByUserNameAsync(string userName)
    {
        return _userRepository.GetByUserNameAsync(userName);
    }

    public Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        return _userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
    }

    public Task<bool> UpdateAsync(User entity)
    {
        return _userRepository.UpdateAsync(entity);
    }
}
