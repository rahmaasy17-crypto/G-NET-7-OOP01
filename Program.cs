using System;
using System.ComponentModel;
using System.Runtime.Intrinsics.X86;
using System.Threading;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{
    #region part 1
    #region Q1
    struct StructStudent
    {
        public int X { get; set; }
        public int Y { get; set; }

        public StructStudent(int x, int y)
        {
            X = x;
            Y = y;
        }

    }
    internal class Classtudent
    {
        public int Age { get; set; }
        public string? Name { get; set; }
        public Classtudent(string name, int age)
        {
            Name = name;
            Age = age;
        }

    }
    #endregion
    #region Q2
    public class Acess_modifiers
    {
        public  int num1;
        private int num2; }

    #endregion
    #endregion
    #region part 2
  
    public enum TicketType { Standard, VIP, IMAX }
    public struct SeatLocation
    {
    public  char _row;
        public  int _number;
        public SeatLocation()
        {
            _row = 'A';
            _number = 1;
        }
        public SeatLocation(char row, int number)
        {
            _row = char.ToUpper(row);
            _number = number;
        }

        public override string ToString()
        {
            return $"{_row}{_number}";
        }
    }
    class Ticket {
        private string _MovieName;
        private TicketType _Type;
        private SeatLocation _Seat;
     //  or
       // public string MovieName { get; set; }
       // public TicketType Type { get; set; }
       // public SeatLocation _Seat { get; set; }
        private double _Price;
        public double Price
        {
            get { return _Price; }
            set
            {
                if (value > 0)
                    _Price = value;
            }
        }
        public Ticket(string MovieName)
        {
            _MovieName = MovieName;
            _Type = TicketType.Standard;
            _Seat = new SeatLocation();
            _Price = 50;
        }
        public Ticket(string MovieName, TicketType Type, char row, int num, double Price)
        {
            _MovieName = MovieName;
            _Type = Type;
            _Seat = new SeatLocation(row, num);
            _Price = Price;
        }
        public double CalcTotal(double taxPercent ) { return _Price + (_Price * taxPercent / 100); }
        public void ApplyDiscount(double discountAmount,out double discount_value )
        {
            if (discountAmount > 0 && discountAmount <= _Price)  // deducts it from Price and sets discountAmount to 0 (consumed). Otherwise, the discount stays unchanged.
            {
                _Price -= discountAmount;
                discount_value = 0;


            }else
                discount_value = discountAmount;

        }
        public void PrintTicket()
        {  
            Console.Write("Movie : ");
            Console.WriteLine(_MovieName);
            Console.Write("Type :  ");
            Console.WriteLine(_Type);
            Console.Write("Seat :  ");
            Console.WriteLine(_Seat);
            Console.Write("Price : ");
            Console.WriteLine(_Price.ToString("F2"));
            Console.Write("Total(14 % tax): ");
            Console.WriteLine(CalcTotal(14).ToString("F2"));
       
               }

       
    }
    #endregion

    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 1
            #region Q1
            //struct is value type > store data in stack This means that any change to the elements in object  will not affect the other instances
            // use it in simple logic to avoid loss memory and it doesn't allow inheritance. I can create constructors but I don't need to create an object to work with it.
            // we use new StructStudent() to specify constructor

            // class is refrance type >refrance in stack and object in heep This means that any change to the elements in object  will affect the other instances
            // use it in complex and big systems and it allow inheritance. I can create constructors and I must create an object to work with it.
            // we use new StructStudent() to craete objeact and specify constructor



            //StructStudent s01 = new StructStudent(10, 20);
            //StructStudent s02 = s01;  // Creates a COPY!
            //Console.WriteLine($"s01 = {s01.X}"); // Output: s01 = 10
            //Console.WriteLine($"s02 = {s02.X}"); // Output: s02 = 10
            //s02.X = 100;
            //Console.WriteLine("After Change s02.X = 100");
            //Console.WriteLine($"s01 = {s01.X}"); // Output: s01 = 10
            //Console.WriteLine($"s02 = {s02.X}"); // Output: s02 = 100



            //Classtudent student01 = new Classtudent("Ahmed", 20);
            //Classtudent student02 = student01; // student02 references the same object as student01
            //Console.WriteLine($"Student01 Name : {student01.Name}"); // Output: Student01 Name : Ahmed
            //Console.WriteLine($"Student02 Name : {student02.Name}"); // Output: Student02 Name : Ahmed
            //student01.Name = "Ali"; 
            //Console.WriteLine("After Modifying Name");
            //Console.WriteLine($"Student01 Name : {student01.Name}"); // Output: Student01 Name : Ali
            //Console.WriteLine($"Student02 Name : {student02.Name}"); // Output: Student02 Name : Ali

            #endregion
            #region Q2
            //Acess_modifiers A = new Acess_modifiers();
            //A.num1 = 4; // valid here bacause num1 is puplic that mean we can use At the project level 
            //A.num2;//invalid  bacause num2 is private that mean we We can't see it outside class
            #endregion
            #region Q3
            //Open Visual > create a new project > select  library class
            //> and then add the functions in calss   making them  public to  can see them outside this assembly
            //[but we cannot debug it only build to create dlls]
            // Then go to your project > right-click on mynamespase > select Independencies 
            //>add project refrance and choose the location of its dlls from the debug folder.Then use it with[using helper ;] and now you can acess methods
            #endregion
            #region Q4
            //Class Library:It's a project where I put a class that have method or anything else I want to use in more than one project
            //but has no Main method and cannot run . It compiles into a .dll file 

            // Why use it?
            //1- Reusability — write once and  use in many projects
            //2-Organization — Separate concerns into different assemblies
            //3-Teamwork — different developers work on different libraries
            //4- Maintenance — fix a bug once, all projects benefit
            #endregion
            #endregion
            #region Movie Ticket Booking System[part 2]
            // Ticket t1= new Ticket("first");
            // Ticket t2= new Ticket("second",TicketType.VIP,'j',99,4000);
            Console.Write(" Enter Movie Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Ticket Type(O= Standard, 1 = VIP,2 = IMAX ): ");
            bool t=Enum.TryParse<TicketType>(Console.ReadLine(), true,out TicketType type);
            Console.Write("Enter Seat Row(A, B, c...): ");
            char row =char.Parse(Console.ReadLine());
            Console.Write("Enter Seat Number: ");
            int num = int.Parse(Console.ReadLine());
            Console.Write("Enter Price: ");
            double price = double.Parse(Console.ReadLine());
            Console.Write("Enter Discount Amount: ");
            double discount=double.Parse(Console.ReadLine());
            Console.WriteLine("");
            Ticket Tic = new Ticket(name, type, row,num,price);
            Console.WriteLine("=== Ticket Info===");
            Tic.PrintTicket();
            Console.WriteLine("");
            Console.WriteLine("== After Discount==");
            Console.Write("Discount Before: ");
            Console.WriteLine(discount.ToString("F2"));
            double discount_value;
            Tic.ApplyDiscount(discount, out discount_value);
            Console.Write("Discount After: ");
            Console.WriteLine(discount_value.ToString("F2"));
            Tic.PrintTicket();
            #endregion

        }
    }
}
