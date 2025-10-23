namespace TDDPractica
{
    public class Funciones
    {
        public static long CalcularFactorial(int n)
        {
            if (n < 0)
                return -1;

            if (n == 0)
                return 1;

            return n * CalcularFactorial(n - 1);
        }

        public static bool EsContrasenyaValida(string contrasenya)
        {
            if (contrasenya == null)
                return false;

            if (contrasenya == "")
                return false;

            if (contrasenya.Length < 8)
                return false;

            if (!contrasenya.Contains("#"))
                return false;

            return true;
        }
    }
}
