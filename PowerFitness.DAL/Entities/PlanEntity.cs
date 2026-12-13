using PowerFitness.DAL.Entities.Enums;

namespace PowerFitness.DAL.Entities
{
    public class PlanEntity : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public PlanType PlanType { get; set; } = PlanType.Basic;
        public ICollection<MembershipEntity> PlanMembers { get; set; } = default!;
    }
}
