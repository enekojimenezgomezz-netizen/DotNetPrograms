using System;

namespace ejercicio1
{
    public class Program
    {
        public static bool SoloNumeros(string texto)
        {
            bool soloNumeros = !string.IsNullOrEmpty(texto);
            for (int i = 0; soloNumeros && i < texto.Length; i++)
            {
                soloNumeros = char.IsDigit(texto[i]);
            }

            return soloNumeros;
        }

        public static bool SoloLetras(string texto)
        {
            bool soloLetras = !string.IsNullOrEmpty(texto);
            for (int i = 0; soloLetras && i < texto.Length; i++)
            {
                soloLetras = char.IsLetter(texto[i]);
            }

            return soloLetras;
        }

        public static bool ContieneLetras(string texto)
        {
            bool hayLetras = false;
            for (int i = 0; texto != null && i < texto.Length && !hayLetras; i++)
            {
                hayLetras = char.IsLetter(texto[i]);
            }

            return hayLetras;
        }

        public static bool ContieneNumeros(string texto)
        {
            bool hayNumeros = false;
            for (int i = 0; texto != null && i < texto.Length && !hayNumeros; i++)
            {
                hayNumeros = char.IsDigit(texto[i]);
            }

            return hayNumeros;
        }

        public static bool ContieneEspeciales(string texto)
        {
            bool hayEspeciales = false;
            for (int i = 0; texto != null && i < texto.Length && !hayEspeciales; i++)
            {
                hayEspeciales = !char.IsLetterOrDigit(texto[i]);
            }

            return hayEspeciales;
        }

        public static string NivelSeguridad(string clave)
        {
            string nivel = "Muy débil";

            if (string.IsNullOrEmpty(clave) || clave.Length < 8 || SoloNumeros(clave))
                return nivel;

            bool hayLetras = ContieneLetras(clave);
            bool hayNumeros = ContieneNumeros(clave);

            if (SoloLetras(clave))
                nivel = "Débil";
            else if ((hayLetras || hayNumeros) && ContieneEspeciales(clave))
                nivel = "Muy fuerte";
            else if (hayLetras && hayNumeros)
                nivel = "Fuerte";

            return nivel;
        }

        static void Main(string[] args)
        {
            Console.Write("Introduce una contraseña: ");
            string clave = Console.ReadLine()!;
            Console.WriteLine($"Nivel de seguridad: {NivelSeguridad(clave)}");
        }
    }
}
