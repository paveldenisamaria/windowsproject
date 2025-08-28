using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace windowsproject
{
    [Serializable]
    public class Bidder :IComparable<Bidder>
    {
        public string Name {  get; set; }
        public int Age {  get; set; }
        public int Id { get; set; }

        public Bidder() { }

        public Bidder(string name, int age, int id)
        {
            Name = name;
            Age = age;
            Id = id;
        }

        public int CompareTo(Bidder other)
        {
            return string.Compare(Name, other.Name,StringComparison.OrdinalIgnoreCase);
        }

      
    }
}
