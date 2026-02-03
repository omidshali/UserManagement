
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserManagement.Domain.Entities;

namespace UserManagement.Infrastructure.Persistence.Configurations
{
    public class TodoConfiguration : IEntityTypeConfiguration<Todo>
    {
        public void Configure(EntityTypeBuilder<Todo> builder)
        {
            builder.ToTable("Todos");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(t=>t.Description)
                .HasMaxLength(1000);

            builder.Property(t => t.Priority)
                .HasConversion<int>(); //Save enum number

            // Indexes for faster queries
            builder.HasIndex(t => t.UserId);
            builder.HasIndex(t => t.IsCompleted);
            builder.HasIndex(t => t.Priority);


            // Relationships
            builder.HasOne(t => t.User)
                .WithMany(u => u.Todos)
                .HasForeignKey(t => t.UserId);

        }
    }
}
