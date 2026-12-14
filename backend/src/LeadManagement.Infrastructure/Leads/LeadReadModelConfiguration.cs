using LeadManagement.Domain.Leads;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LeadManagement.Infrastructure.Leads;

internal sealed class LeadReadModelConfiguration : IEntityTypeConfiguration<LeadReadModel>
{
    public void Configure(EntityTypeBuilder<LeadReadModel> builder)
    {
        builder.ToTable("Leads");

        builder.HasKey(lead => lead.Id);
        builder.Property(lead => lead.Id).ValueGeneratedNever();

        builder.Property(lead => lead.ContactFirstName).HasMaxLength(LeadLimits.NameMaxLength);
        builder.Property(lead => lead.ContactLastName).HasMaxLength(LeadLimits.NameMaxLength);
        builder.Property(lead => lead.ContactPhoneNumber).HasMaxLength(LeadLimits.PhoneNumberMaxLength);
        builder.Property(lead => lead.ContactEmail).HasMaxLength(LeadLimits.EmailMaxLength);
        builder.Property(lead => lead.Suburb).HasMaxLength(LeadLimits.SuburbMaxLength);
        builder.Property(lead => lead.Category).HasMaxLength(LeadLimits.CategoryMaxLength);
        builder.Property(lead => lead.Description).HasMaxLength(LeadLimits.DescriptionMaxLength);
        builder.Property(lead => lead.Price).HasPrecision(18, 2);
        builder.Property(lead => lead.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(lead => new { lead.Status, lead.CreatedAt });
    }
}
