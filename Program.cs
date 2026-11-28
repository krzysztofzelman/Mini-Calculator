decimal firstNumber;
while (true)
{
    Console.WriteLine("Enter the first number:");
    bool isValid = decimal.TryParse(Console.ReadLine(), out firstNumber);
    if (isValid == true)
    {        
        break;
    }
    Console.WriteLine("Invalid number.");
}
Console.WriteLine("Choose operation: +, -, *, /");
string operation = Console.ReadLine() ?? ""; 

Console.WriteLine("Enter the second number:");
bool isSecondNumberValid = decimal.TryParse(Console.ReadLine(), out decimal secondNumber);
if (isSecondNumberValid == false)
{
    Console.WriteLine("Invalid number.");
    return;
}

    if (operation == "+")
{
    Console.WriteLine($"{firstNumber + secondNumber}");
}
else if (operation == "-")
{
    Console.WriteLine($"{firstNumber - secondNumber}");
}
else if (operation == "*")
{
    Console.WriteLine($"{firstNumber * secondNumber}");
}
else if (operation == "/")
{
    if (secondNumber !=0 )
    {
        Console.WriteLine($"{firstNumber / secondNumber}");
    }
    else
    {
        Console.WriteLine("Cannot divide by zero!");
    }
}
