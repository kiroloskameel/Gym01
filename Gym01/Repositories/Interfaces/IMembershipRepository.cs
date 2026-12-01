using Gym01.Entities;
using System.Linq.Expressions;

namespace Gym01.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
    }
}
