using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace windowsproject
{
    public class AuctionContext : DbContext
    {
        public DbSet<Bidder> Bidders { get; set; }
        public DbSet<Bid> Bids{ get; set; }

        public AuctionContext() : base("name=AuctionContext")
        {
        }
    }
}
