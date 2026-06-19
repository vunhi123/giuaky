using Microsoft.EntityFrameworkCore;
using WebApplication6.Models;

namespace WebApplication6.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<EventCategory_BCS240034> EventCategories { get; set; } = null!;
        public DbSet<Event_BCS240034> Events { get; set; } = null!;
        public DbSet<EventImage_BCS240034> EventImages { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<EventCategory_BCS240034>().ToTable("EventCategories_BCS240034");
            modelBuilder.Entity<Event_BCS240034>().ToTable("Events_BCS240034");
            modelBuilder.Entity<EventImage_BCS240034>().ToTable("EventImages_BCS240034");

            modelBuilder.Entity<Event_BCS240034>()
                .HasIndex(e => new { e.Name, e.StartDate })
                .IsUnique();

            modelBuilder.Entity<Event_BCS240034>()
                .HasOne(e => e.EventCategory)
                .WithMany(c => c.Events)
                .HasForeignKey(e => e.EventCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EventImage_BCS240034>()
                .HasOne(i => i.Event)
                .WithMany(e => e.EventImages)
                .HasForeignKey(i => i.EventId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
