using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication2.Properties.Models;

namespace WebApplication2.Backery.API.Config
{
    public class UserModerationConfiguration : IEntityTypeConfiguration<UserModeration>
    {
        public void Configure(EntityTypeBuilder<UserModeration> builder)
        {
            builder.HasKey(m => m.ModerationId);

            builder
                .HasOne(m => m.User)
                .WithMany(u => u.UserModerationsReceived)
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(m => m.Admin)
                .WithMany(u => u.UserModerations)
                .HasForeignKey(m => m.AdminId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
