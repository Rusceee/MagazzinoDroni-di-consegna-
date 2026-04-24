namespace MagazzinoDroni.Domain;

/// <summary>
/// Rappresenta la posizione di un pacco all'interno del magazzino.
/// Coordinate: (settore, livello, riga, colonna)
/// </summary>
public class Posizione
{
    public int Settore { get; }
    public int Livello { get; }
    public int Riga { get; }
    public int Colonna { get; }

    public Posizione(int settore, int livello, int riga, int colonna)
    {
        Settore = settore;
        Livello = livello;
        Riga = riga;
        Colonna = colonna;
    }

    public override string ToString()
    {
        return $"(settore={Settore}, livello={Livello}, riga={Riga}, colonna={Colonna})";
    }
}
