using Gym01.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym01.Contexts.Confurations
{
    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.HasKey(E =>  E.Id);

            builder.Property(X => X.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
             
        }
    }
}
