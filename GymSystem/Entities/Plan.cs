using System.Reflection.Metadata.Ecma335;

namespace GymSystem.Entities
{
    public class Plan:BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public decimal Price { get; set; } 
        public int DurationDays { get; set; } 
        public bool IsActive { get; set; }

        #region Relationships
        public ICollection<MemberShip> memberShips { get; set; } = new HashSet<MemberShip>();
        #endregion
    }
}
