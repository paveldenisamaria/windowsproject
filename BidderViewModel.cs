using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace windowsproject
{
    public class BidderViewModel
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public int Id { get; set; }

        public void UpdateBidder(Bidder bidderToUpdate)
        {
            bidderToUpdate.Name = Name;
            bidderToUpdate.Age = Age;
            bidderToUpdate.Id = Id;
        }
    }

}
