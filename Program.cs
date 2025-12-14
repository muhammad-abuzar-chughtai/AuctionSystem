using Assignment_9.cs;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;

string[] auctionItems = { "Vintage Watch", "Antique Decoration", "Painting Collection", "Royal Attires", "Rare Beads" };

AuctionItem Item = new AuctionItem();
Item.Name = SelectAuctionItem(auctionItems);

Bidder B1 = new Bidder("Alice");
Bidder B2 = new Bidder("Brad");
Bidder B3 = new Bidder("Charolete");

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("**Auction System**");
Console.Write($"We are bidding on a ");
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine(Item.Name);
Console.ForegroundColor = ConsoleColor.White;

Console.ForegroundColor = ConsoleColor.Yellow;
AuctionStarted();

Console.ForegroundColor = ConsoleColor.Magenta;
Console.WriteLine("==============================");
Console.ForegroundColor = ConsoleColor.Cyan;
Console.Write(B1.Name);
Console.WriteLine("\tWhat's your Bid..?");
Console.Write("Bidding Amount: ");
double bidamount1 = Convert.ToDouble(Console.ReadLine());
B1.BidAmount = bidamount1;
Item.BidUpdated += B1.Notify;

//Console.Clear();
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("=======================================================");
Console.ForegroundColor = ConsoleColor.Cyan;
Item.PlaceBid(B1.Name, bidamount1);
Thread.Sleep(5000);
Console.Clear();
Console.ForegroundColor = ConsoleColor.White;

Item.DisplayHighestbid();
Item.DisplayHighestbidder();

Console.ForegroundColor = ConsoleColor.Magenta;
Console.WriteLine("==============================");
Console.ForegroundColor = ConsoleColor.Cyan;
Console.Write(B2.Name);
Console.WriteLine("\tWhat's your Bid..?");
Console.Write("Bidding Amount: ");
double bidamount2 = Convert.ToDouble(Console.ReadLine());
B2.BidAmount = bidamount2;
Item.BidUpdated -= B1.Notify;
Item.BidUpdated += B2.Notify;

//Console.Clear();
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("=======================================================");
Console.ForegroundColor = ConsoleColor.Cyan;
Item.PlaceBid(B2.Name, bidamount2);
Thread.Sleep(5000);
Console.Clear();
Console.ForegroundColor = ConsoleColor.White;

Item.DisplayHighestbid();
Item.DisplayHighestbidder();

Console.ForegroundColor = ConsoleColor.Magenta;
Console.WriteLine("==============================");
Console.ForegroundColor = ConsoleColor.Cyan;
Console.Write(B3.Name);
Console.WriteLine("\tWhat's your Bid..?");
Console.Write("Bidding Amount: ");
double bidamount3 = Convert.ToDouble(Console.ReadLine());
B3.BidAmount = bidamount3;
Item.BidUpdated -= B2.Notify;
Item.BidUpdated += B3.Notify;

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("=======================================================");
Console.ForegroundColor = ConsoleColor.Cyan;
Item.PlaceBid(B3.Name, bidamount3);
Thread.Sleep(5000);
Console.Clear();

Console.ForegroundColor = ConsoleColor.Cyan;
Item.DisplayHighestbid();
Item.DisplayHighestbidder();

Thread.Sleep(2000);
Console.ForegroundColor = ConsoleColor.Magenta;
Console.WriteLine("==============================");
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("**AUCTION CLOSED**");
Item.AuctionSold(Item.Name);
Console.WriteLine();
Console.WriteLine();
Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Gray;

void AuctionStarted()
{
    B1.Item = Item.Name;
    B2.Item = Item.Name;
    B3.Item = Item.Name;
}

string SelectAuctionItem(string[] auctionItems)
{
    int i = new Random().Next(0, auctionItems.Length);
    return auctionItems[i];
}

