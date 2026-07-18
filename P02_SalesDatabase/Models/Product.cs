using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace P02_SalesDatabase.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [MaxLength(50)]
        [Unicode]
        public string Name { get; set; }

        public float Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        [MaxLength(250)]
        public string Description { get; set; } = "No description";

        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}
