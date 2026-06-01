namespace BolilleroSim
{
    public class Bolillero : ICloneable
    {
        // Bolillas que todavía están adentro del bolillero
        private List<Bolilla> _bolillasDisponibles;

        // Bolillas que ya salieron
        private List<Bolilla> _bolillasSacadas;

        private Random _random;

        public Bolillero(int cantidadBolillas)
        {
            _random = new Random();
            _bolillasDisponibles = new List<Bolilla>();
            _bolillasSacadas = new List<Bolilla>();

            // Carga las bolillas del 0 al N
            for (int i = 0; i <= cantidadBolillas; i++)
            {
                _bolillasDisponibles.Add(new Bolilla(i));
            }
        }

        // Constructor privado para el Clone
        private Bolillero(List<Bolilla> disponibles, List<Bolilla> sacadas)
        {
            _random = new Random();
            _bolillasDisponibles = disponibles;
            _bolillasSacadas = sacadas;
        }

        // Saca una bolilla aleatoria del bolillero
        public Bolilla SacarBolilla()
        {
            if (_bolillasDisponibles.Count == 0)
                throw new InvalidOperationException("No quedan bolillas en el bolillero.");

            int indice = _random.Next(_bolillasDisponibles.Count);
            Bolilla bolilla = _bolillasDisponibles[indice];

            _bolillasDisponibles.RemoveAt(indice);
            _bolillasSacadas.Add(bolilla);

            return bolilla;
        }

        // Devuelve todas las bolillas sacadas al bolillero
        public void DevolverBolillas()
        {
            _bolillasDisponibles.AddRange(_bolillasSacadas);
            _bolillasSacadas.Clear();
        }

        // Verifica si la jugada (lista de bolillas) fue acertada, en orden
        public bool JugarUnaVez(List<Bolilla> jugada)
        {
            DevolverBolillas(); // Aseguramos que el bolillero esté completo

            foreach (var bolillaJugada in jugada)
            {
                Bolilla bolillaSacada = SacarBolilla();
                if (!bolillaSacada.Equals(bolillaJugada))
                {
                    DevolverBolillas();
                    return false;
                }
            }

            DevolverBolillas();
            return true;
        }

        // Juega N veces y devuelve cuántas veces acertó
        public int JugarNVeces(List<Bolilla> jugada, int cantidadVeces)
        {
            int aciertos = 0;

            for (int i = 0; i < cantidadVeces; i++)
            {
                if (JugarUnaVez(jugada))
                    aciertos++;
            }

            return aciertos;
        }

        // Clona el bolillero con copias de las bolillas
        public object Clone()
        {
            // Copiamos las listas con nuevas instancias de cada bolilla
            var disponiblesCopia = _bolillasDisponibles
                .Select(b => (Bolilla)b.Clone())
                .ToList();

            var sacadasCopia = _bolillasSacadas
                .Select(b => (Bolilla)b.Clone())
                .ToList();

            return new Bolillero(disponiblesCopia, sacadasCopia);
        }
    }
}