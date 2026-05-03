using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entites
{
    public class Role
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        [ForeignKey("Name")]
        public string roleName { get; set;        }
        public string Description { get; set; } = string.Empty;

    }
}
