int kakor = 0;
int perklick = 1;
int klickpris = 10;

int[] sats = new int[2];


while (true)
{
    Console.WriteLine("Kak klickare");
    Console.WriteLine("SPACE = Kakor");
    Console.WriteLine("U = Uppgradera klick: " + klickpris);
    Console.WriteLine("Q = Avsluta");
    Console.WriteLine("");
    Console.WriteLine("Kakor: " + kakor);
    Console.WriteLine("Kakor pär klick: " + perklick);
    Console.WriteLine("Totala klick " + sats[0]);
    Console.WriteLine("Köpta uppgraderingar " + sats[1]);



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

        sats[1]++;
    }
    else if (key == ConsoleKey.Q)
    {
        Console.WriteLine("Spelet avslutat!");
        
        break;
    }
    

    Console.Clear();
}


