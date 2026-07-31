namespace ECommerce.Application.Users.Interfaces;

using ECommerce.Domain.Users.Entities;

public interface IUserRepository
{
    Task<User?> UserByIdAsync(Guid id);
}