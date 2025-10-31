Random rnd = new Random();
bool nyert = false;
int szamlalo = 0;
char ox;
bool kezdodik = false;
bool egyjatekos = true;
int o = 0;
int x = 0;
char[,] palya =
      {
   {' ',' ',' '},
   {' ',' ',' '},
   {' ',' ',' '}
  };
while (!kezdodik)
{
    Console.WriteLine("1. új játék");
    Console.WriteLine("2. játék folytatása");
    string valasz = Console.ReadLine();
    Console.Clear();
    switch (valasz)
    {

        case "2":
        case "2.":
            {
                StreamReader sr = new StreamReader("tictactoe.txt");
                string sor = sr.ReadLine();
                string[] tomb = sor.Split(',');
                x = Convert.ToInt32(tomb[0]);
                o = Convert.ToInt32(tomb[1]);
                sr.Close();
            }
            break;
    }

    Console.WriteLine("1. egy játékos");
    Console.WriteLine("2. két játékos");
    string valasz1 = Console.ReadLine();
    switch (valasz1)
    {

        case "1":
        case "1.": kezdodik = true; break;
        case "2":
        case "2.": kezdodik = true; egyjatekos = false; break;

    }

}

while (!nyert)
{
    szamlalo++;
    if (szamlalo % 2 == 0)
        ox = '×';
    else
        ox = 'o';
    bool lehet = true;
    do
    {
        lehet = true;
        Kiirat(palya);
        Szinez(ox);
        int sor = 0;
        int oszlop = 0;
        if (!egyjatekos || szamlalo % 2 == 0)
        {
            bool hiba = false;
            do
            {
                hiba = false;
                try
                {
                    Console.WriteLine("Írd be a sor -és oszlopszámát a helynek ahova tenni szeretnél, vesszővel elválasztva!");
                    string szoveg = Console.ReadLine();
                    string[] bontott = szoveg.Split(',');
                    oszlop = Convert.ToInt32(bontott[1]);
                    sor = Convert.ToInt32(bontott[0]);
                    oszlop--;
                    sor--;
                }
                catch { hiba = true; }

            } while (hiba);
        }
        else if (egyjatekos)
        {
            bool johely;
            bool random = true;
            bool vanhely = false;
            int[] xhelyek = { 1, 0, 1, 1, 2 };
            int[] yhelyek = { 1, 1, 0, 2, 1 };
            for (int i = 0; i < xhelyek.Length && !vanhely; i++)
            {
                if (palya[xhelyek[i], yhelyek[i]] == ' ')
                {
                    random = false;
                    vanhely = true;
                    sor = xhelyek[i];
                    oszlop = yhelyek[i];
                }
            }
            if (random)
            {
                do
                {
                    johely = true;
                    sor = rnd.Next(0, 3);
                    oszlop = rnd.Next(0, 3);
                    if (palya[sor, oszlop] != ' ')
                        johely = false;
                } while (!johely);
            }
        }
        if (sor < 3 && sor >= 0 && oszlop < 3 && oszlop >= 0)
            if (palya[sor, oszlop] == ' ')
                palya[sor, oszlop] = ox;
            else
            {
                lehet = false;
                szamlalo--;
            }
        int szam = 0;
        for (int i = 0; i < 3; i++)
        {

            if (!Nyerte(i, 0, i, 1, i, 2, palya))
                szam++;
            if (!Nyerte(0, i, 1, i, 2, i, palya))
                szam++;
        }

        if (!Nyerte(0, 0, 1, 1, 2, 2, palya))
            szam++;
        if (!Nyerte(0, 2, 1, 1, 2, 0, palya))
            szam++;
        int c = 0;
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
            {
                if (palya[i, j] != ' ')
                    c++;
            }

        if (szam < 8 || c == 9)
        {
            Kiirat(palya);
            if (szam < 8)
            {
                Console.WriteLine(ox + " nyert!");
                if (ox == 'o')
                    o++;
                else if (ox == '×')
                    x++;
            }
            else
                Console.WriteLine("Döntetlen");
            Allas('×', x);
            Allas('o', o);

            StreamWriter sw = new StreamWriter("tictactoe.txt");
            sw.WriteLine(x + "," + o);
            sw.Close();
            Console.WriteLine("A kilépéshez írj 'k' betűt, ha folytatod üss entert");
            string szoveg = Console.ReadLine();

            if (szoveg == "k")
                nyert = true;
            else
            {
                for (int i = 0; i < 3; i++)
                {

                    for (int j = 0; j < 3; j++)
                    {
                        palya[i, j] = ' ';
                    }

                }
                szamlalo++;
            }
        }

    } while (!lehet);
}
static void Allas(char ox, int o)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write(ox + " győzelmei: " + o);
    Console.ResetColor();
    for (int i = 0; i < o; i++)
        Console.Write("|");
    Console.WriteLine();
}
static void Kiirat(char[,] palya)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("  1  2  3");
    for (int i = 0; i < 3; i++)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write(i + 1);
        Console.ResetColor();
        for (int j = 0; j < 3; j++)
        {
            Console.Write("[");
            if (palya[i, j] == 'o')
                Console.ForegroundColor = ConsoleColor.Cyan;
            else if (palya[i, j] == '×')
                Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(palya[i, j]);
            Console.ResetColor();
            Console.Write("]");
        }
        Console.WriteLine();
    }
}
static bool Nyerte(int a, int b, int c, int d, int e, int f, char[,] palya)
{
    char elso = palya[a, b];
    char masodik = palya[c, d];
    char harmadik = palya[e, f];
    bool nyert = false;
    if (elso == masodik && masodik == harmadik && elso != ' ')
        nyert = true;
    return nyert;
}
static void Szinez(char ox)
{
    Console.Write("'");
    if (ox == 'o')
        Console.ForegroundColor = ConsoleColor.Cyan;
    else
        Console.ForegroundColor = ConsoleColor.Red;
    Console.Write(ox);
    Console.ResetColor();
    Console.Write("'" + " jön!");
    Console.WriteLine();
}
