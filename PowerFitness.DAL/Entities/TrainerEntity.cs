using PowerFitness.DAL.Entities.Enums;

namespace PowerFitness.DAL.Entities
{
    public class TrainerEntity : FitnessUser
    {
        public Specialties Specialties { get; set; }
        public ICollection<SessionEntity> Sessions { get; set; } = default!;
    }
}
