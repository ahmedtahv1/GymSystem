namespace GymSystem.Entities
{
    public class Member:GymUser
    {
        public string? Photo{ get; set; }


        #region Relationships
        public ICollection<MemberShip> memberShips { get; set; } = new HashSet<MemberShip>();
        #endregion   
    }
}
