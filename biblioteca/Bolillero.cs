public class Bolillero
{
    private List<int> bolillasAdentro;
    private List<int> bolillasAfuera;

    public IAzar Azar { get; set; }

#pragma warning disable CS8618or

    public Bolillero(int cantidadBolillas)
#pragma warning restore CS8618
    {
        bolillasAdentro = new List<int>();
        bolillasAfuera = new List<int>();

        for (int i = 0; i < cantidadBolillas; i++)
        {
            bolillasAdentro.Add(i);
        }
    }
    

    public int SacarBolilla()
    {
        int posicion = Azar.Proximo(bolillasAdentro.Count);

        int bolilla = bolillasAdentro[posicion];

        bolillasAdentro.RemoveAt(posicion);
        bolillasAfuera.Add(bolilla);

        return bolilla;
    }

    public void ReingresarBolillas()
    {
        bolillasAdentro.AddRange(bolillasAfuera);
        bolillasAfuera.Clear();
    }

    public bool Jugar(List<int> jugada)
    {
        foreach (int numero in jugada)
        {
            if (SacarBolilla() != numero)
            {
                return false;
            }
        }

        return true;
    }

    public int JugarNVeces(List<int> jugada, int cantidad)
    {
        int ganadas = 0;

        for (int i = 0; i < cantidad; i++)
        {
            ReingresarBolillas();

            if (Jugar(jugada))
            {
                ganadas++;
            }
        }

        return ganadas;
    }

    public int CantidadAdentro()
    {
        return bolillasAdentro.Count;
    }

    public int CantidadAfuera()
    {
        return bolillasAfuera.Count;
    }
    
}

