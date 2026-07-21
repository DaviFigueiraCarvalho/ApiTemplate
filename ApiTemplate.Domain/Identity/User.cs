using ApiTemplate.Domain.Common;

namespace ApiTemplate.Domain.Identity;

public sealed class User : Entity
{
    private User()
    {
    }

    public User(string username, string passwordHash, AccessLevel accessLevel = AccessLevel.User)
    {
        SetUsername(username);
        SetPasswordHash(passwordHash);
        AccessLevel = accessLevel;
        IsActive = true;
    }

    public string Username { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public AccessLevel AccessLevel { get; private set; }
    public bool IsActive { get; private set; }

    public void SetUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ArgumentException("Username is required.", nameof(username));
        }

        Username = username.Trim().ToLowerInvariant();
        MarkAsUpdated();
    }

    public void SetPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("Password hash is required.", nameof(passwordHash));
        }

        PasswordHash = passwordHash;
        MarkAsUpdated();
    }

    public void SetAccessLevel(AccessLevel accessLevel)
    {
        AccessLevel = accessLevel;
        MarkAsUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkAsUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkAsUpdated();
    }
}
