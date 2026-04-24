using MagazzinoDroni.Domain;

class Program
{
    static Magazzino magazzino = new Magazzino();

    static void Main(string[] args)
    {
        bool esci = false;

        while (!esci)
        {
            Console.WriteLine();
            Console.WriteLine("====== MAGAZZINO DRONI ======");
            Console.WriteLine("1. Inserisci pacco");
            Console.WriteLine("2. Rimuovi pacco");
            Console.WriteLine("3. Verifica cella (libera/occupata)");
            Console.WriteLine("4. Cerca prima posizione libera");
            Console.WriteLine("5. Ottimizza (sposta pacchi da livelli alti a bassi)");
            Console.WriteLine("0. Esci");
            Console.Write("Scelta: ");

            string? scelta = Console.ReadLine();

            switch (scelta)
            {
                case "1":
                    InserisciPacco();
                    break;
                case "2":
                    RimuoviPacco();
                    break;
                case "3":
                    VerificaCella();
                    break;
                case "4":
                    CercaPosizioneLibera();
                    break;
                case "5":
                    Ottimizza();
                    break;
                case "0":
                    esci = true;
                    break;
                default:
                    Console.WriteLine("Scelta non valida.");
                    break;
            }
        }

        Console.WriteLine("Arrivederci!");
    }

    static void InserisciPacco()
    {
        Console.Write("Codice pacco: ");
        string? codice = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(codice))
        {
            Console.WriteLine("Codice non valido.");
            return;
        }

        var (settore, livello, riga, colonna) = LeggiCoordinate();

        if (magazzino.InserisciPacco(settore, livello, riga, colonna, codice))
            Console.WriteLine($"Pacco '{codice}' inserito in ({settore}, {livello}, {riga}, {colonna}).");
        else
            Console.WriteLine("Cella gia' occupata!");
    }

    static void RimuoviPacco()
    {
        var (settore, livello, riga, colonna) = LeggiCoordinate();

        string? rimosso = magazzino.RimuoviPacco(settore, livello, riga, colonna);
        if (rimosso != null)
            Console.WriteLine($"Pacco '{rimosso}' rimosso da ({settore}, {livello}, {riga}, {colonna}).");
        else
            Console.WriteLine("La cella era gia' vuota.");
    }

    static void VerificaCella()
    {
        var (settore, livello, riga, colonna) = LeggiCoordinate();

        if (magazzino.IsLibera(settore, livello, riga, colonna))
        {
            Console.WriteLine("La cella e' LIBERA.");
        }
        else
        {
            string? codice = magazzino.GetPacco(settore, livello, riga, colonna);
            Console.WriteLine($"La cella e' OCCUPATA dal pacco: {codice}");
        }
    }

    static void CercaPosizioneLibera()
    {
        Console.Write("Settore target (0-7): ");
        int settore = int.Parse(Console.ReadLine()!);

        Posizione? pos = magazzino.CercaPrimaPosizioneLibera(settore);
        if (pos != null)
            Console.WriteLine($"Prima posizione libera: {pos}");
        else
            Console.WriteLine("Magazzino completamente pieno!");
    }

    static void Ottimizza()
    {
        int spostati = magazzino.Ottimizza();
        Console.WriteLine($"Ottimizzazione completata: {spostati} pacchi spostati dai livelli alti ai livelli bassi.");
    }

    static (int settore, int livello, int riga, int colonna) LeggiCoordinate()
    {
        Console.Write("Settore (0-7): ");
        int settore = int.Parse(Console.ReadLine()!);
        Console.Write("Livello (0-9): ");
        int livello = int.Parse(Console.ReadLine()!);
        Console.Write("Riga (0-4): ");
        int riga = int.Parse(Console.ReadLine()!);
        Console.Write("Colonna (0-4): ");
        int colonna = int.Parse(Console.ReadLine()!);
        return (settore, livello, riga, colonna);
    }
}
