using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace windowsproject
{
    public class Bid
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int BidAmount { get; set; }

        [Required]
        public string Item { get; set; }

        [ForeignKey("Bidder")]
        public int BidderId { get; set; }

        public virtual Bidder Bidder { get; set; }
    }
}
