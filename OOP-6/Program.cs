namespace OOP_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part one

            //Q1
            //Abstraction is hiding the internal details and showing only the signature to show what it does not how it does it.
            //while encapsulation is hiding for the sake of security, 
            //for example, a method to generate random passwords, we don't need to know how it works, we just need to know that it generates random passwords that is abstraction, but if we want to protect the password from being accessed by unauthorized users, we can use encapsulation to hide the password and only allow authorized users to access it.

            //Q2
            //abstract class is inherited and it's abstract methods are implemented while interface is implemented
            //abstract class can have fields and constructors while interface cannot have any of them.
            //a class can implement multiple interfaces but can only inherit from one abstract class.
            //in abstract class you can have default implementation for some methods while in interface you can't
            //i would choose abstract class when there is an is-a relationship between the classes or i need to provide some default implementation for some methods, while i would choose interface when there is a has-a relationship between the classes or i need to implement multiple inheritance.

            //Q3
            //A- no because you can't create an instance of an abstract class.
            //B- children must provide an implementation of PowerConsumption while they may or may not override Status and they inherit Label as it is,
            //he chose to make PowerConsumption abstract as there is no default implementation and it must be implemented by the children classes,
            //while he chose to make Status virtual as there is a default implementation that can be overridden if needed, and he chose to make Label non-virtual as it is a property that should not be changed by the children classes.
            //C- it will return Standby as Toaster didn't override the Status

            //Q4
            //A- a partial class is a part of a class, 
            //Calculator may have been split into two files because it was a big class , or two developers were working on it at the same time, or to separate the implementation of different features of the class.
            //B- a partial method is a method that is declared in a partial class but it doesn't have an implementation, it's like saying this method may or may not be implemented in another part of the partial class, and if it's not implemented it will be removed by the compiler
            //the code will still run as it will be removed by the compiler
            //C- an extension method must be static and in a static class and the first parameter must have this keyword
            //D- Log: result = 20 
            //$20.00
            #endregion
            #region Part two
            //Ticket ticket = new Ticket(); //Cannot create an instance of the abstract class or interface 'Ticket'
            Cinema cinema = new Cinema("Route");
            cinema.OpenCinema();
            StandardTicket t1 = new StandardTicket("Movie 1", 100, "A1");
            VIPTicket t2 = new VIPTicket("Movie 2", 200, true);
            IMAXTicket t3 = new IMAXTicket("Movie 3", 150, true);
            t1.BookTicket();
            t2.BookTicket();
            t3.BookTicket();
            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);
            cinema.print();

            Console.WriteLine("--- Polymorphism: Final Price per Ticket ---");
            Ticket[] tickets = { t1, t2, t3 };
            foreach(var ticket in tickets)
            {
                Console.WriteLine($"{ticket.GetType().Name} => Final Price: {ticket.PriceAfterTax}");
            }

            Console.WriteLine("--- Extension Method: Receipt ---");
            t2.reciept();
            Console.WriteLine("--- Extension Method: Total Revenue ---");
            decimal totalRevenue = tickets.revenue();
            Console.WriteLine($"Total Revenue: {totalRevenue}");
            cinema.CloseCinema();
            #endregion

        }
    }
}
