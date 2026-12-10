List<string> colors = new List<string> {"red", "green", "blue", "yellow", "purple"};
List<int> scores = new List<int>();
Console.WriteLine(colors.Count);
foreach (string color in colors) {
    Console.Write(color + " ");
}
Console.WriteLine();
colors.Add("orange");
foreach (string color in colors) {
    Console.Write(color + " ");
}
Console.WriteLine();
colors.Remove("green");
foreach (string color in colors) {
    Console.Write(color + " ");
}
Console.WriteLine();
colors.RemoveAt(2);
foreach (string color in colors) {
    Console.Write(color + " ");
}
Console.WriteLine();
colors.Insert(1, "pink");
foreach (string color in colors) {
    Console.Write(color + " ");
}