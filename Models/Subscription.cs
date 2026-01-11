namespace SalaFitness.Models
{
    public class Subscription
    {
        public int SubscriptionId { get; set; }
        public string Name { get; set; }
        public int DurationMonths { get; set; }
        public decimal Price { get; set; }
    }
}
