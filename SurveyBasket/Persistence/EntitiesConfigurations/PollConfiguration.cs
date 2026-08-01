
namespace SurveyBasket.Persistence.EntitiesConfigurations;

public class PollConfiguration : IEntityTypeConfiguration<Poll>
{
    public void Configure(EntityTypeBuilder<Poll> builder)
    {
        builder.HasIndex(x => x.Title).IsUnique();

        builder.Property(x => x.Title).HasMaxLength(maxLength: 100);
        builder.Property(x => x.Summary).HasMaxLength(maxLength: 1500);

        //builder.Property(x => x.CreatedOn).HasDefaultValue(DateTime.UtcNow);
        //builder.Property(x => x.CreatedOn).HasDefaultValueSql(sql: "GETDATE()");
    }
}
