int attempts = 0;

do {
    attempts++;
    Console.WriteLine($"Attempt number: {attempts}");
}
while (attempts < 5);