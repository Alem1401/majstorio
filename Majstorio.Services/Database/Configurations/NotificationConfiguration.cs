using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Majstorio.Services.Database.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.Property(notification => notification.Title).HasMaxLength(ColumnLengths.ShortText).IsRequired();
        builder.Property(notification => notification.Message).HasMaxLength(ColumnLengths.LongText).IsRequired();

        builder.HasOne(notification => notification.User)
            .WithMany(user => user.Notifications)
            .HasForeignKey(notification => notification.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(notification => notification.ServiceRequest)
            .WithMany(request => request.Notifications)
            .HasForeignKey(notification => notification.ServiceRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(notification => notification.EventId).IsUnique();
    }
}
