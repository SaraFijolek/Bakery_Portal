using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication2.Properties.Models;

namespace WebApplication2.Backery.API.Config
{
    public class AdModerationConfiguration : IEntityTypeConfiguration<AdModeration>
    {
        public void Configure(EntityTypeBuilder<AdModeration> builder)
        {
            builder.HasKey(m => m.ModerationId);

            builder
                .HasOne(m => m.Ad)
                .WithMany()
                .HasForeignKey(m => m.AdId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(m => m.Admin)
                .WithMany(u => u.AdModerations)
                .HasForeignKey(m => m.AdminId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
