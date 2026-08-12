using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportTickets.Domain.Entities;

namespace SupportTickets.Infrastructure.Configurations
{
    public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
    {
        public void Configure(EntityTypeBuilder<Ticket> builder)
        {
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Title).IsRequired().HasMaxLength(120);
            builder.Property(t => t.Description).IsRequired().HasMaxLength(2000);
            builder.Property(t => t.CreatedBy).IsRequired().HasMaxLength(256);
            builder.Property(t => t.Priority).HasConversion<string>();
            builder.Property(t => t.Status).HasConversion<string>();
            builder.HasMany(t => t.Comments).WithOne(c => c.Ticket)
                   .HasForeignKey(c => c.TicketId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
