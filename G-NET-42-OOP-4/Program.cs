using System.ComponentModel;
using System.Numerics;
using System.Text;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace G_NET_42_OOP_4
{
    class Ticket
    {
        public int TicketId { get; set; }
        public string MovieName { get; set; }
        public decimal Price { get; set; }

        public decimal PriceAfterTax
        {
            get { return Price * 1.14m; }
        }

        // Method Overriding (can be changed in child classes)
        public virtual void PrintTicket()
        {
            Console.WriteLine($"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP");
        }

        // Method Overloading
        public void SetPrice(decimal price)
        {
            Price = price;
        }

        public void SetPrice(decimal basePrice, decimal multiplier)
        {
            Price = basePrice * multiplier;
        }
    }
    class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"Seat: {SeatNumber}");
        }
    }
    class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; set; }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee} EGP");
        }
    }
    class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"IMAX 3D: {(Is3D ? "Yes" : "No")}");
        }
    }
    class Cinema
    {
        private Ticket[] tickets = new Ticket[10];
        private int count = 0;

        public void OpenCinema()
        {
            Console.WriteLine("========= Cinema Opened =========");
            Console.WriteLine("Projector started.");
        }

        public void CloseCinema()
        {
            Console.WriteLine("========= Cinema Closed =========");
        }

        public void AddTicket(Ticket t)
        {
            tickets[count++] = t;
        }

        public void PrintAllTickets()
        {
            Console.WriteLine("\n========= All Tickets =========");

            for (int i = 0; i < count; i++)
            {
                tickets[i].PrintTicket();
            }
        }
    }
    class TicketProcessor
    {
        public static void ProcessTicket(Ticket t)
        {
            Console.WriteLine("\n========= Process Single Ticket =========");
            t.PrintTicket();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            #region part1
            //    Q1
            //        Static Binding
            //                The method call is resolved at compile time.
            //                The compiler decides which method will be executed before the program runs.
            //                It  happens with method overloading or non-virtual methods.
            //        Dynamic Binding
            //                The method call is resolved at runtime.
            //                The program decides which method to execute while the program is running.
            //                It happens when using method overriding with virtual and override.
            //Q2
            //    Method Overloading>Same method name with different parameters, Happens in the same class,Does not require inheritance
            //    Method Overriding>Redefining a method from a base class,Happens between parent and child classes, Requires inheritance
            //Q3
            //    1-virtual>It allows the method to be overridden in a derived class.
            //    2-override>Used in the derived(child) class.
            //    3-base>Used to call the base class method inside the overridden method.

            #endregion
            Cinema cinema = new Cinema();
            cinema.OpenCinema();

            // Create Tickets
            StandardTicket t1 = new StandardTicket()
            {
                TicketId = 1,
                MovieName = "Inception",
                SeatNumber = "A-5"
            };

            VIPTicket t2 = new VIPTicket()
            {
                TicketId = 2,
                MovieName = "Avengers",
                LoungeAccess = true,
                ServiceFee = 50
            };

            IMAXTicket t3 = new IMAXTicket()
            {
                TicketId = 3,
                MovieName = "Dune",
                Is3D = false
            };

            Console.WriteLine("\n========= SetPrice Test =========");

            t1.SetPrice(150);
            Console.WriteLine("Setting price directly: 150");

            t3.SetPrice(100, 1.8m);
            Console.WriteLine("Setting price with multiplier: 100 x 1.8");

            t2.SetPrice(200);

            // Add tickets to cinema
            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            // Process one ticket
            TicketProcessor.ProcessTicket(t2);

            cinema.CloseCinema();
        }
    }
}
