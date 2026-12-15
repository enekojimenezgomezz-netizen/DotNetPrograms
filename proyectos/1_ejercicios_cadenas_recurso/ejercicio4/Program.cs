using System;
using System.Text;

namespace ejercicio4
{
    public class Program
    {
        public static string SustituyeNumeros(string frase)
        {
            const string DIGITOS = "0123456789";
            StringBuilder resultado = new StringBuilder();

            for (int i = 0; i < frase.Length; i++)
            {
                char caracter = frase[i];
                if (DIGITOS.IndexOf(caracter) >= 0)
                {
                    if (i > 0 && DIGITOS.IndexOf(frase[i - 1]) >= 0)
                        resultado.Append(' ');

                    string numero = caracter switch
                    {
                        '0' => "cero",
                        '1' => "uno",
                        '2' => "dos",
                        '3' => "tres",
                        '4' => "cuatro",
                        '5' => "cinco",
                        '6' => "seis",
                        '7' => "siete",
                        '8' => "ocho",
                        _ => "nueve"
                    };

                    resultado.Append(numero);
                }
                else
                {
                    resultado.Append(caracter);
                }
            }

            return resultado.ToString();
        }

        public static string EliminaLetras(string frase)
        {
            StringBuilder resultado = new StringBuilder();

            for (int i = 0; i < frase.Length; i++)
            {
                char caracter = frase[i];
                if (i > 0 && caracter == frase[i - 1])
                {
                    string letra = frase.Substring(i, 1);
                    if (letra.ToUpperInvariant() != letra.ToLowerInvariant())
                        continue;
                }

                resultado.Append(caracter);
            }

            return resultado.ToString();
        }

        public static string TraduceOnomatopeyas(string frase)
        {
            frase = frase.Replace("jaja", "😂");
            frase = frase.Replace("jeje", "😄");
            frase = frase.Replace("jiji", "😆");
            frase = frase.Replace("jojo", "🤣");

            return frase;
        }

        public static string ConvierteATiko(string frase)
        {
            frase = SustituyeNumeros(frase);
            frase = EliminaLetras(frase);
            return TraduceOnomatopeyas(frase);
        }

        public static string TraducirTiko(string frase)
        {
            return ConvierteATiko(frase);
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Introduce una frase: ");
            string frase = Console.ReadLine()!;
            Console.WriteLine($"Tiko extendido: {ConvierteATiko(frase)}");
        }
    }
}
