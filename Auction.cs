using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace windowsproject
{
    public class Auction
    {
        public List<Offer> offers {  get; set; }
        public List<Bidder> bidders { get; set; }

        

        public Auction() { }
        public Auction(List<Offer> offers, List<Bidder> bidders)
        {
            offers = new List<Offer>();
            bidders = new List<Bidder>();
            
        }

        public void AddOffer(Offer offer)
        {
            if (offers == null) { 
                offers = new List<Offer>(); // Ensure offers list is initialized
            }
            offers.Add(offer);
        }

        public void AddBidder(Bidder bidder)
        {
            if (bidders == null) { 
                bidders = new List<Bidder>(); // Ensure bidders list is initialized
            }
            bidders.Add(bidder);
        }
    }
}
