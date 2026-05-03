using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entites
{
    public class Category{
        public int Id { get; set; }
        public string CategoriesNames { get; set; }
        public string Description { get; set; } = string.Empty;

    }
}
