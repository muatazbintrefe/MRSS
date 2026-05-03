using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entites
{
    public class Request
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public Guid UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
        public TechCategory TechCategory { get; set; }

        public string Description { get; set; } = string.Empty;
        public string Status { get; set; }
        public DateTime EndAt { get; set; }
        public DateTime CreatedAt { get; set; }

        public int Ratings { get; set; }

        public TechCategory TechCategory { get; set; }
        public string TechName { get; set; }
        public string? photoURL { get; set; }
    }
}
