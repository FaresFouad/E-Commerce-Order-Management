using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_CommerceData.Entities
{
    public class Cart : BaseEntity
    {
        [Key]
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    }
}
