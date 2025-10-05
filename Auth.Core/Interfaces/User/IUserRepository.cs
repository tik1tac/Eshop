using Auth.Core.Model;

namespace Auth.Core.Interfaces.User;

public interface IUserRepository:IRepository<UserEntity>
{
    Task<UserEntity> GetUserByIdAsync(Guid Id);
}
