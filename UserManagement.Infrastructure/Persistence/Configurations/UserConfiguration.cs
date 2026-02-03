using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserManagement.Domain.Entities;

namespace UserManagement.Infrastructure.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(256);

            //Relationships
            builder.HasMany(u=>u.Todos)
                .WithOne(t=>t.User).
                HasForeignKey(t=>t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes for faster queries
            builder.HasIndex(u => u.Email)
                .IsUnique();

        }
    }
}
