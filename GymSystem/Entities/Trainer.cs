using GymSystem.Entities.Enums;

namespace GymSystem.Entities
{
    public class Trainer:GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialities Speciality { get; set; }

        #region Relationships
        public ICollection<Session> sessions { get; set; } = new HashSet<Session>(); 
        #endregion

    }
}
