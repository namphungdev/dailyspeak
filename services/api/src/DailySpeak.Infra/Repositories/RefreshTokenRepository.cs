using AutoMapper;
using DailySpeak.Domain.Entities;
using DailySpeak.Domain.Interfaces.Repository;
using DailySpeak.Infra.Data;
using DailySpeak.Infra.Entities;
using Microsoft.EntityFrameworkCore;

namespace DailySpeak.Infra.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public RefreshTokenRepository(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<RefreshTokenEntity>(refreshToken);
        _context.RefreshTokens.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
    {
        var entity = await _context.RefreshTokens
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);

        return entity is null ? null : _mapper.Map<RefreshToken>(entity);
    }

    public async Task RevokeAsync(Guid tokenId, DateTime revokedAtUtc, CancellationToken cancellationToken = default)
    {
        var entity = await _context.RefreshTokens.FirstOrDefaultAsync(x => x.Id == tokenId, cancellationToken);
        if (entity is null || entity.RevokedAtUtc is not null)
        {
            return;
        }

        entity.RevokedAtUtc = revokedAtUtc;
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RevokeAllForUserAsync(Guid userId, DateTime revokedAtUtc, CancellationToken cancellationToken = default)
    {
        var activeTokens = await _context.RefreshTokens
            .Where(x => x.UserId == userId && x.RevokedAtUtc == null)
            .ToListAsync(cancellationToken);

        if (activeTokens.Count == 0)
        {
            return;
        }

        foreach (var token in activeTokens)
        {
            token.RevokedAtUtc = revokedAtUtc;
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}
