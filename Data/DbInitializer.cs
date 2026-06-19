using WebApplication6.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplication6.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.EventCategories.Any())
                return; // already seeded

            var cat1 = new EventCategory_BCS240034 { Name = "Conference", Description = "Professional conferences" };
            var cat2 = new EventCategory_BCS240034 { Name = "Concert", Description = "Music events" };
            var cat3 = new EventCategory_BCS240034 { Name = "Workshop", Description = "Hands-on workshops" };

            context.EventCategories.AddRange(cat1, cat2, cat3);
            context.SaveChanges();

            var events = new List<Event_BCS240034>
            {
                new Event_BCS240034 { Name = "Tech Summit", Price = 99, StartDate = DateTime.UtcNow.AddDays(10), EndDate = DateTime.UtcNow.AddDays(11), Location = "Hanoi", Description = "Tech conference", EventCategoryId = cat1.Id },
                new Event_BCS240034 { Name = "Rock Night", Price = 49, StartDate = DateTime.UtcNow.AddDays(5), EndDate = DateTime.UtcNow.AddDays(5).AddHours(4), Location = "Ho Chi Minh", Description = "Live concert", EventCategoryId = cat2.Id },
                new Event_BCS240034 { Name = "Photography Workshop", Price = 20, StartDate = DateTime.UtcNow.AddDays(20), EndDate = DateTime.UtcNow.AddDays(21), Location = "Da Nang", Description = "Learn photography", EventCategoryId = cat3.Id },
                new Event_BCS240034 { Name = "Cloud Expo", Price = 0, StartDate = DateTime.UtcNow.AddDays(-5), EndDate = DateTime.UtcNow.AddDays(-4), Location = "Hanoi", Description = "Past event", EventCategoryId = cat1.Id },
                new Event_BCS240034 { Name = "Acoustic Evening", Price = 15, StartDate = DateTime.UtcNow.AddDays(2), EndDate = DateTime.UtcNow.AddDays(2).AddHours(3), Location = "Hue", Description = "Acoustic music", EventCategoryId = cat2.Id }
            };

            context.Events.AddRange(events);
            context.SaveChanges();

            var images = new List<EventImage_BCS240034>
            {
                new EventImage_BCS240034 { EventId = events[0].Id, ImageUrl = "https://via.placeholder.com/600x400?text=Tech+Summit", IsThumbnail = true },
                new EventImage_BCS240034 { EventId = events[1].Id, ImageUrl = "https://via.placeholder.com/600x400?text=Rock+Night", IsThumbnail = true },
                new EventImage_BCS240034 { EventId = events[2].Id, ImageUrl = "https://via.placeholder.com/600x400?text=Photography", IsThumbnail = true }
            };

            context.EventImages.AddRange(images);
            context.SaveChanges();
        }
    }
}
