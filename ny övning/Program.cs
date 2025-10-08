int försök;
bool framgång;

Console.WriteLine("Välkommen till mitt gisningspel");

Console.WriteLine("Hur många gissningar vill du ha på dig (1-5)");
string antalförsök = Console.ReadLine();

framgång = int.TryParse(antalförsök, out försök);


while (!framgång || försök < 1 || försök > 5)
{
    Console.Clear();
    Console.WriteLine($"Du får välja mellan 1-5");
    antalförsök = Console.ReadLine();
    framgång = int.TryParse(antalförsök, out försök);


}

while (försök > 0)
{
    Console.WriteLine("Ordet jag tänker på rimmar på gymma");
    string svar = Console.ReadLine();

    if (svar == "rymma")
    {
        Console.WriteLine("Rätt, bra gjort");
        break;
    }
    else
    {
        Console.WriteLine($"fel försök igen, du har nu försök {försök} kvar");
        försök -= 1;
    }
}
Console.ReadLine();