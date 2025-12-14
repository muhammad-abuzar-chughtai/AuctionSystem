using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_9.cs
{
    public delegate void BidUpdate(object obj, EventArgs e);
    public class AuctionItem
    {
        public event EventHandler BidUpdated;
        public string Name { get; set; }
        private double CurrentHighestBid { get; set; }
        private string CurrentHighestBidder { get; set; }
        public AuctionItem() { }

        public void PlaceBid(string currentHighestBidder, double bidamount)
        {
            if (bidamount > CurrentHighestBid)
            {
                CurrentHighestBid = bidamount;
                CurrentHighestBidder = currentHighestBidder;
                // Event to Notify all Bidders that bid is updated.
                OnNotify();
                //Bidder bidder = auctionItem.
            }
            else
            {
                Console.WriteLine("**Bid is Rejected.**");
                Console.WriteLine("Your Bid was less than the current bid.");
            }
        }

        public void DisplayHighestbid()
        {
            Console.WriteLine("Current Highest Bid: " + CurrentHighestBid + " $");
        }
        public void DisplayHighestbidder()
        {
            Console.WriteLine("Current Highest Bidder: " + CurrentHighestBidder);
        }

        public void AuctionSold(string name)
        {
            Console.WriteLine(name + " Sold to " + CurrentHighestBidder);
        }

        protected virtual void OnNotify()
        {
            BidUpdated(this, EventArgs.Empty); 
        }


        //public void BidUpdate(double highest)
        //{
        //    CurrentHighestBid = highest;
        //}
    }
}

