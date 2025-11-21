csharp CMCS_Prototype\Services\IUserService.cs
using System.Threading.Tasks;
using CMCS_Prototype.Models;

namespace CMCS_Prototype.Services
{
    // Minimal user service used by AccountController.
    public interface IUserService
    {
        Task<User?> FindByNameAsync(string username);
        Task<User?> ValidateCredentialsAsync(string username, string password);
        Task<bool> CreateUserAsync(User user, string password);
    }
}