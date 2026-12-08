Console.WriteLine("Enter Temperature in Fahrenheit: ");
double input = Convert.ToDouble(Console.ReadLine());
double celsius = (input - 32) * 5/9;
Console.WriteLine("Temperature in Celsius: " + celsius);