using System;

class Program
{
    static void Main()
    {
        
        int num1 = 20;
        int num2 = 5;

        int sum = num1 + num2;         
        int difference = num1 - num2;   
        int product = num1 * num2;      
        int quotient = num1 / num2;    

        //  results
        Console.WriteLine($"First number: {num1}");
        Console.WriteLine($"Second number: {num2}");
        Console.WriteLine($"Addition: {sum}");
        Console.WriteLine($"Subtraction: {difference}");
        Console.WriteLine($"Multiplication: {product}");
        Console.WriteLine($"Division: {quotient}");
    }
}
