namespace GymSystem.Entities
{
    public class Member:GymUser
    {
        public string? Photo{ get; set; }


        #region Relationships
        public ICollection<MemberPlans> memberPlans { get; set; } = new HashSet<MemberPlans>();
        #endregion   
    }
}
