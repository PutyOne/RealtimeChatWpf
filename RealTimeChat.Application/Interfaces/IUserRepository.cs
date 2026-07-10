using RealTimeChat.Domain.Entities;

namespace RealTimeChat.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User> GetOrCreateUserAsync(string username);

        Task<User?> GetUserByUsernameAsync(string username);
    }
}
