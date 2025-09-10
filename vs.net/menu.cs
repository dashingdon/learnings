// Online C# Editor : https://www.programiz.com/csharp-programming/online-compiler/

using System;

public class menu
{
    public static void Main(string[] args)
    {
        string userInput= "";
        Console.WriteLine("Type 'EXIT' to exit.");
        while(userInput != "exit")
        {
            Console.WriteLine("\nMenu options:");
            Console.WriteLine("1. Addition");
            Console.WriteLine("2. Subtract");
            Console.WriteLine("3. Multiply");
            Console.WriteLine("4. Divide");
            Console.WriteLine("Type \"exit\" to quit \n");

            userInput = Console.ReadLine();
            if(userInput == "1")
                Addition();
            else if(userInput == "2")
                Subtract();
            else if(userInput == "3")
                Multiply();
            else if(userInput == "4")
                Divide();
            else
                Console.WriteLine("\n ==> Incorrect choice. Please try again <==");
        }
    }
   
    public static (double,double) getnumbers()
    {
        string userInput = "";
        double number1 = 0;
        double number2 = 0;
        
        Console.Write("Enter your first number: ");
        userInput = Console.ReadLine();
        number1 = double.Parse(userInput);
        
        Console.Write("Enter your second number: ");
        userInput = Console.ReadLine();
        number2 = double.Parse(userInput);
        
        return (number1,number2);
    }

    public static void Addition()
    {
        var (n1, n2) = getnumbers();
        Console.WriteLine(n1 + n2);
    }
    
    public static void Subtract()
    {
        var (n1, n2) = getnumbers();
        Console.WriteLine(n1 - n2);
    }

    public static void Multiply()
    {
        var (n1, n2) = getnumbers();
        Console.WriteLine(n1 * n2);
    }
    
    public static void Divide()
    {
        var (n1, n2) = getnumbers();
        Console.WriteLine(n1 / n2);
    }
}
