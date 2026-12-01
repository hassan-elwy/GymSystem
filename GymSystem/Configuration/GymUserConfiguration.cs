using GymSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Configuration
{
    public class GymUserConfiguration <T>: IEntityTypeConfiguration<T> where T:GymUser
    {


        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.HasKey(x => x.Id);

            builder.ComplexProperty(x => x.Address);
            builder.Property(x => x.Name)
                        .HasColumnType("varchar")
                        .HasMaxLength(50).IsRequired();


            builder.Property(x => x.Email)
                .HasColumnType("varchar")
                .HasMaxLength(100);
            builder.HasIndex(x => x.Email).IsUnique();

            builder.Property(x => x.Phone)
                .HasColumnType("varchar")
                .HasMaxLength(100);
            builder.HasIndex(x => x.Phone).IsUnique();


            builder.ToTable(x =>
            {
                x.HasCheckConstraint("CheckEmail", "Email like '_%@_%._%'  ");
                x.HasCheckConstraint("checkPhone", "len(Phone) =11 " +
                    "and phone like '010%' " +
                    "or phone like '011%'  " +
                    "or phone like '012%' " +
                    "or phone like '015%'  ");

            }
            );

        }
    }
}
