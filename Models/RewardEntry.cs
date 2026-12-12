namespace Carvixx.Models
{
    // The reward points one completed booking earned. The team's Activity model has no points
    // column, so the points are kept here and the feed is still written as an Activity.
    public class RewardEntry
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int BookingId { get; set; }
        public int Points { get; set; }
        public System.DateTime CreatedAt { get; set; }
    }
}
