using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using static G_NET_26_OOP_1.EX1;
using static G_NET_26_OOP_1.EX2;
using G_NET_26_OOP_1_2_.Movie_Ticket_Booking_System;

namespace G_NET_26_OOP_1_2_
{
   public class Program
   {

        public static void Main(string[] args )
        {
            #region Q1
            //Explain with code example how class and struct behave differently 
            //Answer:
            //Class is a reference type and struct is a value type.
            //When you create an instance (Object, Initialized) of a class, it is stored on the heap and a reference to that memory location is created.
            //When you create an instance of a struct, it is stored on the stack and the value is directly stored in the variable.
            //Example: => Using EX1
            //Animal1 animal1 = new Animal1();
            //animal1.Name = "Coty";
            //Animal1 animal2 = animal1;//A new refrence to the same object.
            //animal2.Name = "Toty";
            //Console.WriteLine(animal1.Name);
            //Animal2 A = new Animal2();
            //A.Name = "Coty";
            //Animal2 B = A; //A new copy is made (Independant from A)
            //B.Name = "Toty";
            //Console.WriteLine(A.Name);
            #endregion
            //Done
            #region Q2
            //Explain the difference between public and private access modifiers with an example. 
            //Answer:
            //Public access modifier makes the member accesible from anywhere in the program.
            //Private access modifier makes the member accesible only within the class it is declared in.
            ////Example: => Using EX2
            //int n1 = 5, n2 = 10;
            //MyClass example= new MyClass(n1,n2);
            //Console.WriteLine(example.Add());
            #endregion
            //Done
            #region Q3
            //Describe the steps to create and use a class library in Visual Studio.
            //Answer:
            //1) Create a new project
            //2) Search for a Class Library
            //3) Write Library code 
            //4) Build code to be (IL) language
            //5) Save then exit
            //6) Open your project
            //7) Go to Solution Explorer -> right click on the project name under search box
            //8) Go to add -> Existing project
            //9) Go to CalculatorEX1 -> CalculatorEX1.proj -> OK
            //10) Go to refrences -> Add refrence -> project -> Check CalculatorEX1 -> OK
            //11) Type using CalculatorEX1;
            //12) Use the library code

            #endregion
            //Done
            #region Q4
            //What is a class library? Why do we use class libraries?
            //Answer:
            //A class library in C# is a collection of compiled types and methods bundled into
            //a single (.dll) file.
            //We use Class library:
            //To make the code more reusable
            //To make the code mainteanable and cleaner
            //To make the code more organized

            #endregion
            //Done
            #region Movie Ticket Booking System

            Console.Write("Enter Movie Name: ");
            string movieName = Console.ReadLine();

            Console.Write("Enter Ticket Type (0 = Standard, 1 = VIP, 2 = IMAX): ");
            int typeInput = int.Parse(Console.ReadLine());

            TicketType type = (TicketType)typeInput;
            Console.Write("Enter Seat Row (A, B, C...): ");
            char row = char.Parse(Console.ReadLine().ToUpper());

            Console.Write("Enter Seat Number: ");
            int number = int.Parse(Console.ReadLine());

            Console.Write("Enter Price: ");
            double price = double.Parse(Console.ReadLine());

            Console.Write("Enter Discount Amount: ");
            double discountAmount = double.Parse(Console.ReadLine());

            double discountBefore = discountAmount; 
            Console.WriteLine("\n===== Ticket Info =====");

            SeatLocation seat = new SeatLocation(row, number);

            Ticket ticket = new Ticket(movieName, type, seat, price);

            ticket.PrintTicket();

            Console.WriteLine($"Total (14% tax) : {ticket.CalcTotal(14):F2}");

            Console.WriteLine("\n===== After Discount =====");

            Console.WriteLine($"Discount Before : {discountBefore:F2}");

            ticket.ApplyDiscount( discountAmount);
            Console.WriteLine($"Discount After  : {discountAmount:F2}");

            ticket.PrintTicket();
            #endregion
            //Done



        }
    }
}