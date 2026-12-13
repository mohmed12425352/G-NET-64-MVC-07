using System.ComponentModel.DataAnnotations.Schema;

namespace PowerFitness.DAL.Entities
{
    public class MembershipEntity : BaseEntity
    {
        public DateTime EndDate { get; set; }

        public int MemberId { get; set; }
        public MemberEntity Member { get; set; } = default!;

        public int PlanId { get; set; }
        public PlanEntity Plan { get; set; } = default!;

        [NotMapped]
        public string Status => CreatedAt > DateTime.Now ? "Scheduled" : (EndDate > DateTime.Now ? "Active" : "Expired");

        [NotMapped]
        public bool IsActive => CreatedAt <= DateTime.Now && EndDate > DateTime.Now;
    }
}
