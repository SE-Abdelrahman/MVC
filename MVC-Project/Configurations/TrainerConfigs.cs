using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_Project.Entities.DetailsEntities;

namespace MVC_Project.Configurations
{
    public class TrainerConfigs : GymUserConfigs<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public override void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(x => x.CreatedAt)
                   .HasDefaultValueSql("GETDATE()")
                   .HasColumnName("JoinDate");
            base.Configure(builder);
        }
    }
}
