using System;
using System.Text;

namespace ejercicio3
{
    public class Program
    {
        public static string Normaliza(string cadena)
        {
            const string TILDES = "áéíóúäëïöü";
            const string SUSTITUCIONES = "aeiouaeiou";

            cadena = cadena.ToLowerInvariant();
            StringBuilder normalizada = new StringBuilder();

            foreach (char caracter in cadena)
            {
                if (char.IsLetter(caracter))
                {
                    int posicion = TILDES.IndexOf(caracter);
                    if (posicion >= 0)
                        normalizada.Append(SUSTITUCIONES[posicion]);
                    else
                        normalizada.Append(caracter);
                }
            }

            return normalizada.ToString();
        }

        static void Main(string[] args)
        {
            Console.Write("Introduce una cadena: ");
            string cadena = Console.ReadLine()!;
            Console.WriteLine($"Normalizada: {Normaliza(cadena)}");
        }
    }
}
