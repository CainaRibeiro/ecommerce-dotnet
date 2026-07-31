namespace ECommerce.Domain.Users.Entities;

using ECommerce.Domain.Users.Enums;
using ECommerce.Domain.Users.ValueObjects;

public class User : BaseEntity
{
    public string Name { get; private set; }
    public Email Email { get; private set; }
    public string PasswordHash { get; private set; }
    public Role Role { get; private set; }
    public Status Status { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public User(string name, string email, string password_hash, Role role, Status status, DateTime? deleted_at)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(name));

        if (string.IsNullOrWhiteSpace(password_hash))
            throw new ArgumentException("Password hash cannot be null or empty.", nameof(password_hash));

        Name = name;
        Email = new Email(email);
        PasswordHash = password_hash;
        Role = role;
        Status = status;
        DeletedAt = deleted_at;
    }

    public bool CanOrder()
    {
        return Status == Status.Active && Role == Role.Customer;
    }

    public bool IsAdmin()
    {
        return Role == Role.Admin && Status == Status.Active;
    }
}   
