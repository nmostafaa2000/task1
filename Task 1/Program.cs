namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("             *Hello In Carpet Cleaning Service*");
            Console.WriteLine("Carpet Cleaning Service Price List :");
            int SmallRoomPrice = 25;
            int LargeRoomPrice = 35;
            double SalesTax = 0.06;
            Console.WriteLine("Small Room = 25$");
            Console.WriteLine("Large Room = 35$");
            Console.WriteLine("Sales Tax = 6%");

            Console.WriteLine("What Number of small carpet rooms do you want ? ");
            int SmallRoom = int.Parse(Console.ReadLine());

            Console.WriteLine("What Number of large carpet rooms do you want ? ");
            int LargeRoom = int.Parse(Console.ReadLine());


            double smallcost = SmallRoom * SmallRoomPrice;
            double largecost = LargeRoom * LargeRoomPrice;
            double Totalcost = smallcost + largecost;
            double Tax = Totalcost * 0.06 ;
            double Total = Totalcost + Tax;


            Console.WriteLine("smallcost =  " + smallcost + "$" );
            Console.WriteLine("Largecost =  " + largecost + "$");
            Console.WriteLine("Totalcost =  " + Totalcost + "$");
            Console.WriteLine("Tax =  " + Tax + "$");
            Console.WriteLine("Total Price =  " + Total + "$");
            Console.WriteLine("            *This estimate is valid for 30 days*");


        }
    }
}






