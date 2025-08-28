using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace windowsproject
{
    public class Offer :IComparable<Offer>
    {
        public int Amount {  get; set; }
        public string Item { get; set; }
        public Offer() { }
        public Offer(int amount,string item)
        {
            Amount = amount;
            Item = item;
        }

        public int CompareTo(Offer other) { 
        return string.Compare(Item, other.Item,StringComparison.Ordinal);
        }

        
    }
}
