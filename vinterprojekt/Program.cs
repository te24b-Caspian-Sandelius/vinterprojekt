int kakor = 0;
int perklick = 1;
int klickpris = 10;

int [] sats = new int[2];

List <string> uppgraderingar = new List<string>();

while (true)
{
    Console.WriteLine("Kak klickare");
    Console.WriteLine("Kakor: " + kakor);
    Console.WriteLine("Kakor pär klick: " + perklick);
    Console.WriteLine("SPACE = Kakor");
    Console.WriteLine("U = Uppgradera klick: " + klickpris);
    Console.WriteLine("Q = Avsluta");
    Console.WriteLine("");
    Console.WriteLine("Totala klick");
    Console.WriteLine("Köpta uppgraderingar");  

  

        ConsoleKey key = Console.ReadKey(true).Key;

        if (key == ConsoleKey.Spacebar)
        {
            kakor += perklick;
            sats[0]++;
        }

        else if (key == ConsoleKey.U && kakor >= klickpris)
        {
            kakor -= klickpris;
            perklick++;
            klickpris += 5;

            sats [1]++;
        }
        else if (key == ConsoleKey.Q)
            break;
    Console.Clear();
}


Console.WriteLine("Spelet avslutat!");