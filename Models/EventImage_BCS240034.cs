using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication6.Models
{
    public class EventImage_BCS240034
    {
        public int Id { get; set; }

        [Required]
        public string ImageUrl { get; set; } = null!;

        public bool IsThumbnail { get; set; }

        [ForeignKey("Event_BCS240034")]
        public int EventId { get; set; }

        public Event_BCS240034? Event { get; set; }
    }
}
