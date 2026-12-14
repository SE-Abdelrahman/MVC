using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_Project.Entities.DetailsEntities;

namespace MVC_Project.Configurations
{
    public class MemberConfigurations : GymUserConfigs<Member> , IEntityTypeConfiguration<Member>
    {
        public override void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(x => x.CreatedAt)
                   .HasDefaultValueSql("GETDATE()")
                   .HasColumnName("JoinDate");
            base.Configure(builder);
        }
    }
}
