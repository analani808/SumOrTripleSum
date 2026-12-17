Console.Write("Enter the first number: ");
int firstNumber = int.Parse(Console.ReadLine());

Console.Write("Enter the second number: ");
int secondNumber = int.Parse(Console.ReadLine());

int sum = firstNumber + secondNumber;

if (firstNumber == secondNumber)
{
    Console.WriteLine("Result: " + (sum * 3));
}
else
{
    Console.WriteLine("Result: " + sum);
}
