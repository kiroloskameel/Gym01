using Gym01.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym01.Contexts.Confurations
{
    public class MemberConfiguration : GymUserConfigurations<Member>, IEntityTypeConfiguration<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(x => x.CreatedAt)
                     .HasColumnName("JoinDate")
                     .HasColumnType("datetime2")
                     .HasDefaultValueSql("GETDATE()");

            base.Configure(builder);
        }
    }
}
