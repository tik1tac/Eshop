using Auth.Core.Model;
using Auth.Core.Model.Config;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Persistence
{
    public class AuthContext : IdentityDbContext<UserEntity, IdentityRole<Guid>, Guid>
    {
        public AuthContext(DbContextOptions options)
    : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new ConfigUser());
        }

        public DbSet<UserEntity> Users => Set<UserEntity>();
        public DbSet<ShippingAddress> Address => Set<ShippingAddress>();
    }
}
