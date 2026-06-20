using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace e_ticaret
{
    [Table("Table_Customer")]
    internal class Customer
    {
        [Key]
        public int customer_id { get; set; }

        [Required]
        [MaxLength(50)]
        public string customer_name { get; set; }


        [Required]
        [MaxLength(50)]
        public string customer_surname { get; set; }

        [Required]
        [MaxLength(50)]
        public string customer_email { get; set; }

        [Required]
        [MaxLength(50)]
        public string customer_telephone { get; set; }

        public virtual ICollection<CustomerProduct> CustomerProducts { get; set; }

    }
}
