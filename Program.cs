Console.WriteLine("Enter you Level: ");
int level = Convert.ToInt32(Console.ReadLine());

String title;

switch (level) {
    case 100:
        title = "Junior Associate";
        break;
    case 200:
        title = "Senior Associate";
        break;
    case 300:
        title = "Manager";
        break;
    case 400:
        title = "Senior Manager";
        break;
    default:
        title = "Associate";
        break;
}
Console.WriteLine($"Your title is: {title}");