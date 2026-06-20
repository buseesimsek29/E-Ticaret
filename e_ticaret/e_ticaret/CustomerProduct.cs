using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace e_ticaret
{
    [Table("Table_CustomerProduct")]
    internal class CustomerProduct
    {
        [Key]

        public int cuspro_id { get; set; }

        [ForeignKey("Customer")]

        public int customer_id { get; set; }

        [ForeignKey("Product")]

        public int product_id { get; set; }

        public virtual Customer Customer { get; set; }

        public virtual Product Product { get; set; }


    }
}
