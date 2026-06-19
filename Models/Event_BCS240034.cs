using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;

namespace WebApplication6.Models
{
    public class Event_BCS240034
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        [Range(0, double.MaxValue, ErrorMessage = "Price must be >= 0")]
        public decimal Price { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime EndDate { get; set; }

        [Required]
        public string Location { get; set; } = null!;

        public string? Description { get; set; }

        [ForeignKey("EventCategory_BCS240034")]
        public int EventCategoryId { get; set; }

        public EventCategory_BCS240034? EventCategory { get; set; }

        public ICollection<EventImage_BCS240034> EventImages { get; set; } = new List<EventImage_BCS240034>();
    }
}
