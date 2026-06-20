using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace e_ticaret
{

    [Table("Table_Category")]
    internal class Category
    {
        [Key]

        public int category_id { get; set; }

        [Required,MaxLength(50)]

        public string category_name { get; set; }

        public virtual ICollection<Product> Products { get; set; }

    }
}
