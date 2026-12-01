using GymSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Configuration
{
    public class TrainerConfiguration :GymUserConfiguration<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public new void  Configure(EntityTypeBuilder<Trainer> builder)
        {
            base.Configure(builder);
            
            builder
            .Property(x => x.CreatedAt)
            .HasDefaultValueSql("GetDate()");
           
            builder
            .Property(x => x.HiredAt)
            .HasDefaultValueSql("GetDate()");



        }
    }
}
