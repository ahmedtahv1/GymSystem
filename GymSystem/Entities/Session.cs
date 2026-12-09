namespace GymSystem.Entities
{
    public class Session:BaseEntity
    {
        public string Description { get; set; } = default!;
        public int Capacity { get; set; } 
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }

 
        #region Relationships
        public Trainer trainer { get; set; } = default!;
        public int TrainerID { get; set; } 
        #endregion

    }
}
