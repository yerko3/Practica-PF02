using TDDPractica;

namespace TestPruebasUnitariasApp
{
    [TestClass]
    public sealed class FuncionesTest
    {
        [TestMethod]
        public void CalcularFactorial_NumeroNegativo_DeberiaDevolverMenosUno()
        {
            int n = -5;
            long resultado = Funciones.CalcularFactorial(n);
            Assert.AreEqual(-1, resultado);
        }

        [TestMethod]
        public void CalcularFactorial_Cero_DeberiaDevolverUno()
        {
            int n = 0;
            long resultado = Funciones.CalcularFactorial(n);
            Assert.AreEqual(1, resultado);
        }

        [TestMethod]
        public void CalcularFactorial_Tres_DeberiaDevolverSeis()
        {
            int n = 3;
            long resultado = Funciones.CalcularFactorial(n);
            Assert.AreEqual(6, resultado);
        }

        [TestMethod]
        public void CalcularFactorial_Cinco_DeberiaDevolverCientoVeinte()
        {
            int n = 5;
            long resultado = Funciones.CalcularFactorial(n);
            Assert.AreEqual(120, resultado);
        }
        [TestMethod]
        public void EsContrasenyaValida_Null_DeberiaDevolverFalse()
        {
            string contrasenya = null;
            bool resultado = Funciones.EsContrasenyaValida(contrasenya);
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void EsContrasenyaValida_Vacia_DeberiaDevolverFalse()
        {
            string contrasenya = "";
            bool resultado = Funciones.EsContrasenyaValida(contrasenya);
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void EsContrasenyaValida_MenorDeOchoCaracteres_DeberiaDevolverFalse()
        {
            string contrasenya = "abc12";
            bool resultado = Funciones.EsContrasenyaValida(contrasenya);
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void EsContrasenyaValida_SinAlmohadilla_DeberiaDevolverFalse()
        {
            string contrasenya = "abcdefgh";
            bool resultado = Funciones.EsContrasenyaValida(contrasenya);
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void EsContrasenyaValida_Correcta_DeberiaDevolverTrue()
        {
            string contrasenya = "abc123#xyz";
            bool resultado = Funciones.EsContrasenyaValida(contrasenya);
            Assert.IsTrue(resultado);
        }
    }
}
