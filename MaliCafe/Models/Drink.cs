using System;
using System.Collections.Generic;
using System.Text;

namespace MaliCafe.Models
{
    public class Drink
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Price { get; set; }
        public string? Image { get; set; }
    }
}
