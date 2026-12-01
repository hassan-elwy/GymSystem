using GymSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Configuration
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.HasKey(x => x.Id);


            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");

            builder.ToTable(t =>
            {

                t.HasCheckConstraint("DurationCheck", "DurationDays between 1 and 365");
            });


        }
    }
}
