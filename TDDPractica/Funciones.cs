namespace TDDPractica
{
    public class Funciones
    {
        public static bool EsContrasenyaValida(string contrasenya)
        {
            if (contrasenya == null)
                return false;

            if (contrasenya == "")
                return false;

            if (contrasenya.Length < 8)
                return false;

            if (!contrasenya.Contains('#'))
                return false;

            return true;
        }
    }
}
