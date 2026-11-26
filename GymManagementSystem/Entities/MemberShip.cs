using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagementSystem.Entities
{
    public class MemberShip:BaseEntity
    {

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string Status { get {

                if (StartDate > DateTime.Now)
                    return "UpComming";
                else if (EndDate > DateTime.Now)
                    return "Active";

                return "Expired";

            }
        }

        #region Member-MemberShip

        public int MemberId { get; set; }

        public Memeber Memeber { get; set; } = default!;
        #endregion

        #region Plan-MemberShip

        public int PlanId { get; set; }

        public Plan Plan { get; set; } = default!;
        #endregion
    }
}
