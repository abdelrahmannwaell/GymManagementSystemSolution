namespace GymManagementSystemOnline.Entities
{
    public class Session:BaseEntity
    {
        public string Description { get; set; } = default!;

        public int Capacity { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }


        public Trainer Trainer { get; set; } = default!;

        public int TrainerId { get; set; }
    }
}
