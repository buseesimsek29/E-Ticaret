using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace e_ticaret
{
    [Table("Table_Product")]
   internal class Product
    {
        [Key]

        public int product_id { get; set; }

        [Required,MaxLength(50)]

        public string product_name { get; set; }

        [Required]
        public decimal product_price { get; set; }

        [ForeignKey("Category")]
        public int category_id { get; set; } 

        public virtual Category Category { get; set; }

        public virtual ICollection<CustomerProduct> CustomerProducts { get; set; }

        
        
    }
}
