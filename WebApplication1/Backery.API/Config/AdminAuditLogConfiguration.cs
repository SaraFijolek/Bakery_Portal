using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication2.Properties.Models;

namespace WebApplication2.Backery.API.Config
{
    public class AdminAuditLogConfiguration : IEntityTypeConfiguration<AdminAuditLog>
    {
        public void Configure(EntityTypeBuilder<AdminAuditLog> builder)
        {
            builder.HasKey(l => l.LogId);

            builder
                .HasOne(l => l.Admin)
                .WithMany(u => u.AdminAuditLogs)
                .HasForeignKey(l => l.AdminId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
