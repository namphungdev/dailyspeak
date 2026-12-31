using AutoMapper;
using DailySpeak.Domain.Entities;
using DailySpeak.Domain.Interfaces.Repository;
using DailySpeak.Infra.Data;
using DailySpeak.Infra.Entities;
using Microsoft.EntityFrameworkCore;

namespace DailySpeak.Infra.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UserRepository(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<User> AddAsync(User entity)
    {
        var dataEntity = _mapper.Map<UserEntity>(entity);
        _context.USERS.Add(dataEntity);
        await _context.SaveChangesAsync();
        return _mapper.Map<User>(dataEntity);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        if (!Guid.TryParse(id, out var userId))
        {
            return false;
        }

        var userEntity = await _context.USERS.FindAsync(new object[] { userId });
        if (userEntity is null)
        {
            return false;
        }

        _context.USERS.Remove(userEntity);
        var effectRow = await _context.SaveChangesAsync();
        return effectRow > 0;
    }

    public async Task<User[]> GetAllAsync()
    {
        var dataEntities = await _context.USERS.AsNoTracking().ToListAsync();
        return _mapper.Map<User[]>(dataEntities);
    }

    public async Task<User> GetByIdAsync(string id)
    {
        if (!Guid.TryParse(id, out var userId))
        {
            return null!;
        }

        var dataEntity = await _context.USERS
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == userId);

        return dataEntity is null ? null! : _mapper.Map<User>(dataEntity);
    }

    public async Task<User> GetByUserNameAsync(string userName)
    {
        var dataEntity = await _context.USERS
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserName == userName);

        return dataEntity is null ? null! : _mapper.Map<User>(dataEntity);
    }

    public async Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        var dataEntity = await _context.USERS
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Email == normalizedEmail, cancellationToken);

        return dataEntity is null ? null : _mapper.Map<User>(dataEntity);
    }

    public async Task<bool> UpdateAsync(User entity)
    {
        var existingEntity = await _context.USERS.FindAsync(new object[] { entity.id });
        if (existingEntity is null)
        {
            return false;
        }

        _mapper.Map(entity, existingEntity);
        var effectRow = await _context.SaveChangesAsync();
        return effectRow > 0;
    }
}
