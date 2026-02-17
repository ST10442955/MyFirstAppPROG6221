namespace MyFirstApp
{
    internal class Program
    {
        //Entry point of thr program. All code execution starts from here
        static void Main(string[] args)
        {
            Console.WriteLine("This is MyFirstApp first app");
            Console.WriteLine("My name is Ulashka.");

            Console.Write("Welcome to coding in c#");
            Console.Write("Hello");
            Console.WriteLine();

            //String manipulation

            //String concatenation

            String name = "Ulashka";
            int age = 100;

            Console.WriteLine("My name is " + name + " and I am "+ age + " years old.");

            //STRING concatenation
            Console.WriteLine($"My name is {name} and I am {age} years old!");

            //prompt the user to input by using Read Line Method
            Console.WriteLine("Enter the users name.");
            string Name = Console.ReadLine();

            //How do you take in user input and print the user input out?



        }
    }
}
