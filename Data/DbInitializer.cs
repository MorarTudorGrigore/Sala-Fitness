using SalaFitness.Models;
using SalaFitness.Data;

namespace Sala_Fitness.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.EnsureCreated();
            if (!context.Subscriptions.Any())
            {
                context.Subscriptions.Add(new Subscription
                {
                    Name = "Abonament Standard",
                    DurationMonths = 1,
                    Price = 150
                });
                context.SaveChanges();
            }

            if (!context.Trainers.Any())
            {
                context.Trainers.Add(new Trainer
                {
                    FirstName = "Alex",
                    LastName = "Fitness",
                    Specialty = "Cardio"
                });
                context.SaveChanges();
            }
        }
    }
}