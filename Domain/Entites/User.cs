using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entites
{
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Orders { get; set; }
        public int orderID { get; set; }
        public Role Role { get; set; }
        [ForeignKey("Role")]
        public Guid RoleId { get; set; }
    }
}
