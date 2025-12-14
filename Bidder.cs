using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_9.cs
{
    public class Bidder
    {
        public string Name { get; set; }
        public double BidAmount { get; set; }
        public string Item { get; set; }

        public Bidder(string name) 
        {
            Name = name;
            //BidAmount = bidamount;
            //Item = item;
        }

        public void Notify(object obj, EventArgs e)
        {
            Console.WriteLine("Notifying All Bidders — The Bid Was Updated.");
            Console.WriteLine($"{Name} placed a new highest bid {BidAmount} $, on {Item}!");
        }
         

    }
}
