using BeerCounter.Application.Abstractions.Data;
using BeerCounter.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace BeerCounter.Infrastructure.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<User>> ListAsync(CancellationToken cancellationToken)
    {
        return await _db.Users
            .AsNoTracking()
            .OrderBy(user => user.Username)
            .ToListAsync(cancellationToken);
    }

    public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        return _db.Users.FirstOrDefaultAsync(user => user.Username == username, cancellationToken);
    }

    public Task<bool> ExistsAsync(string username, CancellationToken cancellationToken)
    {
        return _db.Users.AnyAsync(user => user.Username == username, cancellationToken);
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
