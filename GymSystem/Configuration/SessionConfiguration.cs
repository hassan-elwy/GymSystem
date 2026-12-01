using GymSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Configuration
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        void IEntityTypeConfiguration<Session>.Configure(EntityTypeBuilder<Session> builder)
        {

            builder.HasKey(x => x.Id);

            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("TimingCheck", "startDate < EndDate ");
                t.HasCheckConstraint("CapacityCheck", "Capacity between 1 and 25");

            });


            //*Relation*//
            builder
                .HasOne(x=>x.Trainer)
                .WithMany(x=>x.sessions)
                .HasForeignKey(x=>x.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
            


        }
    }
}
