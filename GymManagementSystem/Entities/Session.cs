namespace GymManagementSystem.Entities
{
    public class Session:BaseEntity
    {
        public string Description { get; set; } = default!;

        public int Capacity { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }


        #region Traineer-Session Relation
        public int TrainnerId { get; set; }

        public Trainner Trainner { get; set; } = default!;
        #endregion
    }
}
