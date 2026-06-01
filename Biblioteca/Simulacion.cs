namespace BolilleroSim
{
    public class Simulacion
    {
        // =============================================
        // PARTE 2 - Sin Hilos
        // =============================================

        // Simula sin usar hilos, de forma secuencial
        public long SimularSinHilos(Bolillero bolillero, List<Bolilla> jugada, int cantSimulaciones)
        {
            long aciertos = 0;

            for (int i = 0; i < cantSimulaciones; i++)
            {
                if (bolillero.JugarUnaVez(jugada))
                    aciertos++;
            }

            return aciertos;
        }

        // =============================================
        // PARTE 2 - Con Hilos
        // =============================================

        // Simula usando múltiples hilos, cada uno con su propio clon del bolillero
        public long SimularConHilos(Bolillero bolillero, List<Bolilla> jugada, int cantSimulaciones, int cantHilos)
        {
            long aciertos = 0;
            object lockObj = new object(); // Para proteger el contador compartido

            int simulacionesPorHilo = cantSimulaciones / cantHilos;
            Thread[] hilos = new Thread[cantHilos];

            for (int i = 0; i < cantHilos; i++)
            {
                // Clonamos el bolillero para que cada hilo tenga el suyo
                Bolillero bolilleroClon = (Bolillero)bolillero.Clone();

                hilos[i] = new Thread(() =>
                {
                    long aciertosParciales = 0;

                    for (int j = 0; j < simulacionesPorHilo; j++)
                    {
                        if (bolilleroClon.JugarUnaVez(jugada))
                            aciertosParciales++;
                    }

                    // Sumamos al contador global de forma segura
                    lock (lockObj)
                    {
                        aciertos += aciertosParciales;
                    }
                });
            }

            // Arrancamos todos los hilos
            foreach (var hilo in hilos)
                hilo.Start();

            // Esperamos que todos terminen
            foreach (var hilo in hilos)
                hilo.Join();

            return aciertos;
        }

        // =============================================
        // PARTE 3 - Async / Await
        // =============================================

        // Simula de forma asíncrona usando Tasks
        public async Task<long> SimularConHilosAsync(Bolillero bolillero, List<Bolilla> jugada, int cantSimulaciones, int cantHilos)
        {
            int simulacionesPorHilo = cantSimulaciones / cantHilos;
            List<Task<long>> tareas = new List<Task<long>>();

            for (int i = 0; i < cantHilos; i++)
            {
                // Clonamos el bolillero para cada tarea
                Bolillero bolilleroClon = (Bolillero)bolillero.Clone();

                Task<long> tarea = Task.Run(() =>
                {
                    long aciertosParciales = 0;

                    for (int j = 0; j < simulacionesPorHilo; j++)
                    {
                        if (bolilleroClon.JugarUnaVez(jugada))
                            aciertosParciales++;
                    }

                    return aciertosParciales;
                });

                tareas.Add(tarea);
            }

            // Esperamos que todas las tareas terminen y sumamos
            long[] resultados = await Task.WhenAll(tareas);
            long totalAciertos = resultados.Sum();

            return totalAciertos;
        }
    }
}