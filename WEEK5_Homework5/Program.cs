namespace WEEK5_Homework5;

class Program
{
    static void Main(string[] args)
    {
        // Task 1:
        
        Console.WriteLine("Task 1, please enter a number: ");
        var enteredNumber = Convert.ToDecimal(Console.ReadLine());
        if (enteredNumber % 5 == 0)
        {
            Console.WriteLine("Yes");
        }
        else
        {
            Console.WriteLine("No");
        }
        
        
        // Task 2
        Console.WriteLine("Task 2\nPlease Enter First Number: ");
        var x = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Please Enter Second Number: ");
        var y =  Convert.ToDouble(Console.ReadLine());
        
        var lowestNumber = Math.Min(x, y);
        var highestNumber = Math.Max(x, y);
        
        var addition = x + y;
        var multiply = x * y;
        var subtract = highestNumber - lowestNumber;
        var divide = "";
        if (lowestNumber == 0)
        {
            divide = "Not Allowed To Divide By Zero";
        }
        else
        {
            divide = Convert.ToString(highestNumber / lowestNumber);
        }
        
        Console.WriteLine($"+: {addition}\n-: {subtract}\n*: {multiply}\n/: {divide}");

        // Task 3
        
        Console.WriteLine("Task 3\nPlease Enter First Number: ");
        var a = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Please Enter Second Number: ");
        var b =  Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($"Starting:\na = {a}\nb = {b}");
        var c = a;
        a = b;
        b = c;
        Console.WriteLine($"Ending:\na = {a}\nb = {b}");
        
        
        // Task 4
        Console.WriteLine("Task 4\nPlease Enter a Number: ");
        var num = Convert.ToDecimal(Console.ReadLine());
        
        for (var i = 1; i < 10; i++)
        {
            Console.WriteLine(i*num);
        }
        
        // Task 5
        Console.WriteLine("Task 5\nPlease Enter a Number: ");
        var enteredNum = Convert.ToInt32(Console.ReadLine());

        for (var i = 1; i <= enteredNum; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i*i);
            }
        }

    }
}