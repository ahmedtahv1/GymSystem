
namespace GymSystem.Entities
{
    public class MemberPlans:BaseEntity
    {

        public int PlanID { get; set; } 
        public Plan plan { get; set; } = default!;

        public int MemberID { get; set; }
        public Member member { get; set; } = default!;

        public DateTime StartDate{ get; set; }
        public DateTime EndDate{ get; set; }

    }
}
