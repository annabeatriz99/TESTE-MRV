using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LeadManagement.Infrastructure.EventSourcing;

internal sealed class StoredEventConfiguration : IEntityTypeConfiguration<StoredEvent>
{
    public void Configure(EntityTypeBuilder<StoredEvent> builder)
    {
        builder.ToTable("LeadEvents");

        builder.HasKey(storedEvent => storedEvent.Id);

        builder.HasIndex(storedEvent => new { storedEvent.AggregateId, storedEvent.Version }).IsUnique();

        builder.Property(storedEvent => storedEvent.EventType).HasMaxLength(200);
    }
}
