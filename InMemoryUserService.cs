csharp CMCS_Prototype\Services\InMemoryUserService.cs
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using CMCS_Prototype.Models;

namespace CMCS_Prototype.Services
{
    // In-memory user store for development/testing. Not for production.
    public class InMemoryUserService : IUserService
    {
        private readonly ConcurrentDictionary<string, (User user, string hashedPassword)> _users
            = new();

        private readonly PasswordHasher<User> _hasher = new();

        public Task<User?> FindByNameAsync(string username)
        {
            if (_users.TryGetValue(username.ToLowerInvariant(), out var entry))
                return Task.FromResult<User?>(entry.user);
            return Task.FromResult<User?>(null);
        }

        public Task<User?> ValidateCredentialsAsync(string username, string password)
        {
            if (!_users.TryGetValue(username.ToLowerInvariant(), out var entry))
                return Task.FromResult<User?>(null);

            var verification = _hasher.VerifyHashedPassword(entry.user, entry.hashedPassword, password);
            if (verification == PasswordVerificationResult.Success ||
                verification == PasswordVerificationResult.SuccessRehashNeeded)
            {
                return Task.FromResult<User?>(entry.user);
            }
            return Task.FromResult<User?>(null);
        }

        public Task<bool> CreateUserAsync(User user, string password)
        {
            var key = user.UserName!.ToLowerInvariant();

            if (_users.ContainsKey(key))
                return Task.FromResult(false);

            var hashed = _hasher.HashPassword(user, password);
            _users[key] = (user, hashed);
            return Task.FromResult(true);
        }
    }
}