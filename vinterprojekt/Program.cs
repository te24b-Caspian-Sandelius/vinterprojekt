int kakor = 0;
int perklick = 1;
int klickpris = 10;

while (true)
{
    Console.WriteLine("Kak klickare");
    Console.WriteLine("Kakor: " + kakor);
    Console.WriteLine("Kakor pär klick: " + perklick);
    Console.WriteLine("SPACE = Kakor");
    Console.WriteLine("U = Uppgradera klick: " + klickpris);
    Console.WriteLine("Q = Avsluta");

  
  
        ConsoleKey key = Console.ReadKey(true).Key;

        if (key == ConsoleKey.Spacebar)
            kakor += perklick;


        else if (key == ConsoleKey.U && kakor >= klickpris)
        {
            kakor -= klickpris;
            perklick++;
            klickpris += 5;
        }
        else if (key == ConsoleKey.Q)
            break;
    Console.Clear();
}


Console.WriteLine("Spelet avslutat!");