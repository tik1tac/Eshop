using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auth.Core.Model.Config;

internal class ConfigUser : IEntityTypeConfiguration<UserEntity>
{
    public void Configure(EntityTypeBuilder<UserEntity> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id)
            .ValueGeneratedOnAdd();
        
        builder.HasMany(p=>p.Address)
            .WithOne(p=>p.User)
            .HasForeignKey(p=>p.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
