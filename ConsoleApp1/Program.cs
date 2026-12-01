//Amin Torabi
//Nov 30
//It's gonna take three numbers and give you the largest number
Console.Clear();
try
{
    Console.ForegroundColor=ConsoleColor.Red;
    System.Console.WriteLine("Please tap to start");
    Console.ResetColor();
    Console.ReadKey(true);
    await Task.Delay(2000);
    Console.Clear();
    Console.ForegroundColor=ConsoleColor.Red;
    System.Console.WriteLine("Please enter the numbers");
    Console.ResetColor();
    await Task.Delay(1000);
    Console.Write("Number(1/3): ");
    var number1=Convert.ToDouble(Console.ReadLine());
    Console.Write("Number(2/3): ");
    var number2=Convert.ToDouble(Console.ReadLine());
    Console.Write("Number(3/3): ");
    var number3=Convert.ToDouble(Console.ReadLine());
    //Int32 changed to the Double
    if(number1>=number2)
    {
        if(number1>=number3)
            System.Console.WriteLine($"The largest number: {number1}");
    }
    if(number2>=number1)
    {
        if(number2>=number3)
            System.Console.WriteLine($"The largest number: {number2}");
    }
    if(number3>=number1)
    {
        if(number3>=number2)
            System.Console.WriteLine($"The largest number: {number3}");
    }
}    
catch(FormatException)
{
    Console.WriteLine("Invalid input, please enter a number");
}
catch(OverflowException)    
{
    Console.WriteLine("Invalid input, please enter the correct number");
}
catch
{
    Console.WriteLine("Ivalid input, please try again");
}
finally
{
    Console.ForegroundColor=ConsoleColor.Red;
    Console.WriteLine("Good luck!");
    Console.ResetColor();
}
//This practice has done with "if" and "try-catch" 