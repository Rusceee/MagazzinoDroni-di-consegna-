namespace MagazzinoDroni.Domain;

/// <summary>
/// Gestione del magazzino automatizzato per droni.
/// Griglia 3D: 8 settori, 10 livelli, 5 righe x 5 colonne per livello.
/// Ogni cella contiene un codice pacco (stringa) oppure null se vuota.
/// </summary>
public class Magazzino
{
    public const int NUM_SETTORI = 8;
    public const int NUM_LIVELLI = 10;
    public const int NUM_RIGHE = 5;
    public const int NUM_COLONNE = 5;

    // griglia[settore][livello][riga][colonna] -> codice pacco o null
    private string?[][][][] griglia;

    public Magazzino()
    {
        griglia = new string?[NUM_SETTORI][][][];
        for (int s = 0; s < NUM_SETTORI; s++)
        {
            griglia[s] = new string?[NUM_LIVELLI][][];
            for (int l = 0; l < NUM_LIVELLI; l++)
            {
                griglia[s][l] = new string?[NUM_RIGHE][];
                for (int r = 0; r < NUM_RIGHE; r++)
                {
                    griglia[s][l][r] = new string?[NUM_COLONNE];
                }
            }
        }
    }

    // ========== 3. GESTIONE CELLE ==========

    /// <summary>
    /// Verifica se una cella è libera.
    /// </summary>
    public bool IsLibera(int settore, int livello, int riga, int colonna)
    {
        return griglia[settore][livello][riga][colonna] == null;
    }

    /// <summary>
    /// Inserisce un pacco nella posizione indicata.
    /// Restituisce true se l'inserimento è riuscito, false se la cella era già occupata.
    /// </summary>
    public bool InserisciPacco(int settore, int livello, int riga, int colonna, string codicePacco)
    {
        if (!IsLibera(settore, livello, riga, colonna))
            return false;

        griglia[settore][livello][riga][colonna] = codicePacco;
        return true;
    }

    /// <summary>
    /// Rimuove un pacco dalla posizione indicata.
    /// Restituisce il codice del pacco rimosso, oppure null se la cella era vuota.
    /// </summary>
    public string? RimuoviPacco(int settore, int livello, int riga, int colonna)
    {
        string? pacco = griglia[settore][livello][riga][colonna];
        griglia[settore][livello][riga][colonna] = null;
        return pacco;
    }

    /// <summary>
    /// Restituisce il codice del pacco in una cella, oppure null se vuota.
    /// </summary>
    public string? GetPacco(int settore, int livello, int riga, int colonna)
    {
        return griglia[settore][livello][riga][colonna];
    }

    // ========== 1. RICERCA PRIMA POSIZIONE LIBERA ==========

    /// <summary>
    /// Cerca la prima posizione libera a partire dal settore target.
    /// Scorre i livelli dal basso (0) verso l'alto (9), riga per riga.
    /// Se il settore è pieno, passa al settore successivo (circolare).
    /// Restituisce null se il magazzino è completamente pieno.
    /// </summary>
    public Posizione? CercaPrimaPosizioneLibera(int settoreTarget)
    {
        for (int offset = 0; offset < NUM_SETTORI; offset++)
        {
            int s = (settoreTarget + offset) % NUM_SETTORI;

            for (int l = 0; l < NUM_LIVELLI; l++)
            {
                for (int r = 0; r < NUM_RIGHE; r++)
                {
                    for (int c = 0; c < NUM_COLONNE; c++)
                    {
                        if (IsLibera(s, l, r, c))
                            return new Posizione(s, l, r, c);
                    }
                }
            }
        }

        return null; // magazzino pieno
    }

    // ========== 2. RIORGANIZZAZIONE / OTTIMIZZAZIONE ==========

    /// <summary>
    /// Sposta i pacchi dai livelli alti (7, 8, 9) ai livelli bassi (0, 1, 2)
    /// fino a esaurimento di uno dei due insiemi.
    /// Restituisce il numero di pacchi spostati.
    /// </summary>
    public int Ottimizza()
    {
        // 1. Trova tutti i pacchi nei livelli alti (7, 8, 9)
        List<Posizione> daSpostare = new List<Posizione>();
        for (int s = 0; s < NUM_SETTORI; s++)
        {
            for (int l = 7; l <= 9; l++)
            {
                for (int r = 0; r < NUM_RIGHE; r++)
                {
                    for (int c = 0; c < NUM_COLONNE; c++)
                    {
                        if (!IsLibera(s, l, r, c))
                            daSpostare.Add(new Posizione(s, l, r, c));
                    }
                }
            }
        }

        // 2. Trova tutte le celle libere nei livelli bassi (0, 1, 2)
        List<Posizione> celleLibere = new List<Posizione>();
        for (int s = 0; s < NUM_SETTORI; s++)
        {
            for (int l = 0; l <= 2; l++)
            {
                for (int r = 0; r < NUM_RIGHE; r++)
                {
                    for (int c = 0; c < NUM_COLONNE; c++)
                    {
                        if (IsLibera(s, l, r, c))
                            celleLibere.Add(new Posizione(s, l, r, c));
                    }
                }
            }
        }

        // 3. Sposta i pacchi dai livelli alti ai livelli bassi
        int spostati = 0;
        int limite = Math.Min(daSpostare.Count, celleLibere.Count);

        for (int i = 0; i < limite; i++)
        {
            Posizione da = daSpostare[i];
            Posizione a = celleLibere[i];

            string? codice = RimuoviPacco(da.Settore, da.Livello, da.Riga, da.Colonna);
            InserisciPacco(a.Settore, a.Livello, a.Riga, a.Colonna, codice!);
            spostati++;
        }

        return spostati;
    }
}
