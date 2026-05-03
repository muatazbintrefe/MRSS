using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Entites;

namespace Domain.Entites
{
    public class TechCategory
    {
        public Guid Id { get; set; }
        public Guid TechId { get; set; } = Guid.Empty;

        public string Name { get; set; }
        [ForeignKey("Name")]
        public string Description { get; set; } = string.Empty;
    }
}
