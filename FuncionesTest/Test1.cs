namespace FuncionesTest
{
    [TestClass]
    public sealed class Test1
    {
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
