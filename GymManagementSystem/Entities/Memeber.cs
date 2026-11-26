namespace GymManagementSystem.Entities
{
    public class Memeber:GymUser
    {
        public string? Photo { get; set; }


        #region Member-MemberShip
        public ICollection<MemberShip> MemberSubscriptions { get; set; } = default!;

        #endregion
    }
}
