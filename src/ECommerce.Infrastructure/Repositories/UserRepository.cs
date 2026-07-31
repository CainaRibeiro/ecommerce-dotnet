using ECommerce.Application.Users.Interfaces;
using ECommerce.Domain.Users.Entities;
using ECommerce.Infrastructure.Persistence;

namespace ECommerce.Infrastructure.Repositories;

public class UserRepository(AppDbContext context) : IUserRepository
{
    private readonly AppDbContext _context = context;

    public async Task<User?> UserByIdAsync(Guid userId)
    {
        return await _context.Users.FindAsync(userId);
    }
}