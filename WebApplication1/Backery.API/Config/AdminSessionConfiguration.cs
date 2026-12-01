using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication2.Properties.Models;

namespace WebApplication2.Backery.API.Config
{
    public class AdminSessionConfiguration : IEntityTypeConfiguration<AdminSession>
    {
        public void Configure(EntityTypeBuilder<AdminSession> builder)
        {
            builder.HasKey(s => s.SessionId);

            builder
                .HasOne(s => s.Admin)
                .WithMany(u => u.AdminSessions)
                .HasForeignKey(s => s.AdminId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
