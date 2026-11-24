using System.ComponentModel.DataAnnotations.Schema;

namespace Gym01.Entities
{
    public class Membership : BaseEntity
    {
        public int MemberId { get; set; }
        public Member Member { get; set; } = default!;

        public int PlanId { get; set; }
        public Plan Plan { get; set; } = default!;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // column to indicate if the membership is active or expired
        [NotMapped] 
        public string Status => StartDate > DateTime.Now ? "Upcoming" 
                                : EndDate > DateTime.Now ? "Active" 
                                : "Expired";
    }
}
