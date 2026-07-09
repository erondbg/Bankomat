Console.WriteLine("Vuvedi PIN");
int pin = 1234;
pin = int.Parse(Console.ReadLine());
while (pin != 1234)
{
        Console.WriteLine("Greshen PIN, Opitai pak!");
        pin = int.Parse(Console.ReadLine());
}
Console.WriteLine("Dobre doshul!");
Console.WriteLine("1 - Balans" +
    " 2 - Teglene" +
    " 3 - Izhod");
int izbor = int.Parse(Console.ReadLine());
switch (izbor)
{
    case 1:
        Console.WriteLine("Balans: 2 500evro");
        break;
    case 2:
        Console.WriteLine("Teglene...");
        break;
    case 3:
        Console.WriteLine("Dovizhdane!");
        break;

    default:
        Console.WriteLine("Nevaliden izbor!");
        break;
}

    