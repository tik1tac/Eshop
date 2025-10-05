using Auth.Core.Interfaces.User;
using Auth.Core.Model;

namespace Auth.Infrastructure.Persistence.Repository;

public class UserRepository : RepositoryBase<UserEntity>, IUserRepository
{
    public UserRepository(AuthContext context) : base(context)
    {
    }

    public async Task<UserEntity> GetUserByIdAsync(Guid Id)=> (await GetByConditionAsync((p => p.Id.Equals(Id)))).FirstOrDefault();
}
