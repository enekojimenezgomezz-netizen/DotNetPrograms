using System;

namespace ejercicio2
{
    public class Program
    {
        public static bool EsPalindroma(string frase)
        {
            const string TILDES = "áéíóúü";
            const string SUSTITUCIONES = "aeiouu";

            frase = frase.ToLowerInvariant();
            string fraseLimpia = "";

            foreach (char caracter in frase)
            {
                if (char.IsLetterOrDigit(caracter))
                {
                    int posicion = TILDES.IndexOf(caracter);
                    if (posicion >= 0)
                        fraseLimpia += SUSTITUCIONES[posicion];
                    else
                        fraseLimpia += caracter;
                }
            }

            bool palindroma = true;
            for (int i = 0; i < fraseLimpia.Length / 2 && palindroma; i++)
            {
                palindroma = fraseLimpia[i] == fraseLimpia[fraseLimpia.Length - 1 - i];
            }

            return palindroma;
        }

        static void Main(string[] args)
        {
            Console.Write("Introduce una frase: ");
            string frase = Console.ReadLine()!;

            if (EsPalindroma(frase))
                Console.WriteLine("Es palíndroma");
            else
                Console.WriteLine("No es palíndroma");
        }
    }
}
