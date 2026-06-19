using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace WebApplication6.Models
{
    public class EventCategory_BCS240034
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public ICollection<Event_BCS240034> Events { get; set; } = new List<Event_BCS240034>();
    }
}
