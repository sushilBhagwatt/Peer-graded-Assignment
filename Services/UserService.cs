using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public class UserService
{
    // Changed to Dictionary for O(1) lookups instead of O(n)
    private readonly Dictionary<int, User> _users = new();
    private int _nextId = 1;
    private readonly object _lock = new(); // Thread safety

    public UserService()
    {
        // Seed with some initial data
        var user1 = new User 
        { 
            Id = _nextId++, 
            Name = "John Doe", 
            Email = "john.doe@example.com", 
            PhoneNumber = "+1234567890",
            CreatedAt = DateTime.UtcNow
        };
        _users.Add(user1.Id, user1);
        
        var user2 = new User 
        { 
            Id = _nextId++, 
            Name = "Jane Smith", 
            Email = "jane.smith@example.com", 
            PhoneNumber = "+0987654321",
            CreatedAt = DateTime.UtcNow
        };
        _users.Add(user2.Id, user2);
    }

    public IEnumerable<User> GetAllUsers(int? skip = null, int? take = null)
    {
        lock (_lock)
        {
            // Return a copy to prevent external modification
            var query = _users.Values.OrderBy(u => u.Id).AsEnumerable();
            
            // Apply pagination if specified
            if (skip.HasValue)
            {
                query = query.Skip(skip.Value);
            }
            
            if (take.HasValue)
            {
                query = query.Take(take.Value);
            }
            
            return query.ToList();
        }
    }

    public int GetTotalCount()
    {
        lock (_lock)
        {
            return _users.Count;
        }
    }

    public User? GetUserById(int id)
    {
        if (id <= 0)
        {
            return null;
        }

        lock (_lock)
        {
            // O(1) lookup with Dictionary
            return _users.TryGetValue(id, out var user) ? user : null;
        }
    }

    public User CreateUser(User user)
    {
        if (user == null)
        {
            throw new ArgumentNullException(nameof(user), "User cannot be null");
        }

        lock (_lock)
        {
            // Check for duplicate email (case-insensitive)
            if (_users.Values.Any(u => u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"A user with email '{user.Email}' already exists");
            }

            // Thread-safe ID assignment
            user.Id = _nextId++;
            user.CreatedAt = DateTime.UtcNow;
            _users.Add(user.Id, user);
            
            return user;
        }
    }

    public User? UpdateUser(int id, User updatedUser)
    {
        if (id <= 0)
        {
            return null;
        }

        if (updatedUser == null)
        {
            throw new ArgumentNullException(nameof(updatedUser), "Updated user cannot be null");
        }

        lock (_lock)
        {
            if (!_users.TryGetValue(id, out var existingUser))
            {
                return null;
            }

            // Check if email is being changed to an existing email (case-insensitive)
            if (!existingUser.Email.Equals(updatedUser.Email, StringComparison.OrdinalIgnoreCase))
            {
                if (_users.Values.Any(u => u.Id != id && u.Email.Equals(updatedUser.Email, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new InvalidOperationException($"A user with email '{updatedUser.Email}' already exists");
                }
            }

            existingUser.Name = updatedUser.Name;
            existingUser.Email = updatedUser.Email;
            existingUser.PhoneNumber = updatedUser.PhoneNumber;

            return existingUser;
        }
    }

    public bool DeleteUser(int id)
    {
        if (id <= 0)
        {
            return false;
        }

        lock (_lock)
        {
            // O(1) deletion with Dictionary
            return _users.Remove(id);
        }
    }

    public IEnumerable<User> SearchUsers(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return GetAllUsers();
        }

        lock (_lock)
        {
            var term = searchTerm.ToLower();
            return _users.Values
                .Where(u => u.Name.ToLower().Contains(term) || 
                           u.Email.ToLower().Contains(term))
                .OrderBy(u => u.Id)
                .ToList();
        }
    }
}
