using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.Entities
{
    public class Trainner:GymUser
    {

        public DateTime HireDate { get; set; }
        public Specialities Speciality { get; set; }

        #region Trainner-Session Relation

        public ICollection<Session> Sessions { get; set; } = default!;
        #endregion
    }
}
