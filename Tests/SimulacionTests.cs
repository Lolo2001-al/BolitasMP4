using BolilleroSim;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bolilas.Tests
{
    [TestClass]
    public class BolillaTests
    {
        [TestMethod]
        public void Bolilla_TieneElNumeroCorreecto()
        {
            var bolilla = new Bolilla(5);
            Assert.AreEqual(5, bolilla.Numero);
        }

        [TestMethod]
        public void Bolilla_Clone_DevuelveUnaCopiaDiferente()
        {
            var bolilla = new Bolilla(3);
            var copia = (Bolilla)bolilla.Clone();

            // Mismo número pero objetos distintos
            Assert.AreEqual(bolilla.Numero, copia.Numero);
            Assert.AreNotSame(bolilla, copia);
        }

        [TestMethod]
        public void Bolilla_Equals_DosBolillasConMismoNumero()
        {
            var b1 = new Bolilla(7);
            var b2 = new Bolilla(7);
            Assert.IsTrue(b1.Equals(b2));
        }

        [TestMethod]
        public void Bolilla_Equals_DosBolillasConDistintoNumero()
        {
            var b1 = new Bolilla(1);
            var b2 = new Bolilla(2);
            Assert.IsFalse(b1.Equals(b2));
        }
    }

    [TestClass]
    public class BolilleroTests
    {
        [TestMethod]
        public void Bolillero_SacarBolilla_DevuelveUnaBolilla()
        {
            var bolillero = new Bolillero(9); // Bolillas del 0 al 9
            var bolilla = bolillero.SacarBolilla();
            Assert.IsNotNull(bolilla);
        }

        [TestMethod]
        public void Bolillero_SacarBolilla_ElNumeroEstaEnRango()
        {
            var bolillero = new Bolillero(9);
            var bolilla = bolillero.SacarBolilla();
            Assert.IsTrue(bolilla.Numero >= 0 && bolilla.Numero <= 9);
        }

        [TestMethod]
        public void Bolillero_DevolverBolillas_ReponeLasBolillasSacadas()
        {
            var bolillero = new Bolillero(2); // 0, 1, 2 = 3 bolillas

            // Sacamos todas
            bolillero.SacarBolilla();
            bolillero.SacarBolilla();
            bolillero.SacarBolilla();

            // Las devolvemos
            bolillero.DevolverBolillas();

            // Ahora debería poder sacar de vuelta
            var bolilla = bolillero.SacarBolilla();
            Assert.IsNotNull(bolilla);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Bolillero_SacarBolilla_LanzaExcepcionSiEstaVacio()
        {
            var bolillero = new Bolillero(0); // Solo tiene bolilla 0
            bolillero.SacarBolilla(); // Primera: ok
            bolillero.SacarBolilla(); // Segunda: debe tirar excepción
        }

        [TestMethod]
        public void Bolillero_Clone_DevuelveUnClon()
        {
            var bolillero = new Bolillero(5);
            var clon = (Bolillero)bolillero.Clone();

            Assert.IsNotNull(clon);
            Assert.AreNotSame(bolillero, clon);
        }

        [TestMethod]
        public void Bolillero_Clone_ElClonFuncionaIndependiente()
        {
            var bolillero = new Bolillero(5);
            var clon = (Bolillero)bolillero.Clone();

            // Sacamos bolillas del clon, el original no se debe ver afectado
            clon.SacarBolilla();
            clon.SacarBolilla();

            // El original sigue teniendo todas sus bolillas
            var bolillaOriginal = bolillero.SacarBolilla();
            Assert.IsNotNull(bolillaOriginal);
        }
    }

    [TestClass]
    public class SimulacionTests
    {
        // Jugada de prueba con bolillas de un bolillero chico
        private List<Bolilla> JugadaSimple()
        {
            return new List<Bolilla> { new Bolilla(0) };
        }

        // =============================================
        // Tests Sin Hilos
        // =============================================

        [TestMethod]
        public void SimularSinHilos_DevuelveUnNumeroEntre0YCantSimulaciones()
        {
            var bolillero = new Bolillero(9);
            var jugada = JugadaSimple();
            var sim = new Simulacion();

            long resultado = sim.SimularSinHilos(bolillero, jugada, 100);

            Assert.IsTrue(resultado >= 0 && resultado <= 100);
        }

        [TestMethod]
        public void SimularSinHilos_ConCeroSimulacionesDevuelveCero()
        {
            var bolillero = new Bolillero(9);
            var jugada = JugadaSimple();
            var sim = new Simulacion();

            long resultado = sim.SimularSinHilos(bolillero, jugada, 0);

            Assert.AreEqual(0, resultado);
        }

        // =============================================
        // Tests Con Hilos
        // =============================================

        [TestMethod]
        public void SimularConHilos_DevuelveUnNumeroEntre0YCantSimulaciones()
        {
            var bolillero = new Bolillero(9);
            var jugada = JugadaSimple();
            var sim = new Simulacion();

            long resultado = sim.SimularConHilos(bolillero, jugada, 100, 4);

            Assert.IsTrue(resultado >= 0 && resultado <= 100);
        }

        [TestMethod]
        public void SimularConHilos_ConUnSoloHiloFuncionaBien()
        {
            var bolillero = new Bolillero(9);
            var jugada = JugadaSimple();
            var sim = new Simulacion();

            long resultado = sim.SimularConHilos(bolillero, jugada, 50, 1);

            Assert.IsTrue(resultado >= 0 && resultado <= 50);
        }

        // =============================================
        // Tests Async
        // =============================================

        [TestMethod]
        public async Task SimularConHilosAsync_DevuelveUnNumeroEntre0YCantSimulaciones()
        {
            var bolillero = new Bolillero(9);
            var jugada = JugadaSimple();
            var sim = new Simulacion();

            long resultado = await sim.SimularConHilosAsync(bolillero, jugada, 100, 4);

            Assert.IsTrue(resultado >= 0 && resultado <= 100);
        }

        [TestMethod]
        public async Task SimularConHilosAsync_ConUnaSolaTaskFuncionaBien()
        {
            var bolillero = new Bolillero(9);
            var jugada = JugadaSimple();
            var sim = new Simulacion();

            long resultado = await sim.SimularConHilosAsync(bolillero, jugada, 50, 1);

            Assert.IsTrue(resultado >= 0 && resultado <= 50);
        }
    }
}