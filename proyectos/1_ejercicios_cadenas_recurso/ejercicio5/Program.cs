using System;
using System.Text;

namespace ejercicio5
{
    public class Program
    {
        public static string PidePalabraAAdivinar()
        {
            Console.Write("Introduce la palabra a adivinar: ");
            string palabra = Console.ReadLine()!.Trim().ToUpperInvariant();
            return palabra;
        }

        public static int PideMaximoFallos()
        {
            Console.Write("Introduce el número máximo de fallos: ");
            int maximoFallos = int.Parse(Console.ReadLine()!);
            return maximoFallos;
        }

        public static bool EstaLetraEnLetras(char letra, string letras)
        {
            return letras.IndexOf(letra) >= 0;
        }

        static char PideLetra(string palabraParcialmenteAdivinada, string letrasFalladas)
        {
            char letra;
            bool letraRepetida;

            do
            {
                Console.Write("Introduce una letra: ");
                letra = char.Parse(Console.ReadLine()!.Trim().ToUpperInvariant());

                letraRepetida = EstaLetraEnLetras(letra, palabraParcialmenteAdivinada)
                    || EstaLetraEnLetras(letra, letrasFalladas);
            }
            while (letraRepetida);

            return letra;
        }

        public static void MuestraEstadoJuego(string palabraParcialmenteAdivinada, string letrasFalladas)
        {
            Console.Write("Palabra:");
            foreach (char letra in palabraParcialmenteAdivinada)
            {
                Console.Write($" {letra}");
            }

            Console.WriteLine();
            Console.Write("Fallos:");
            foreach (char letra in letrasFalladas)
            {
                Console.Write($" {letra}");
            }

            Console.WriteLine();
        }

        public static void AñadeLetraALetrasPalabraAMostrar(
            string palabraAAdivinar, in char letra, StringBuilder palabraParcialmenteAdivinada)
        {
            for (int i = 0; i < palabraAAdivinar.Length; i++)
            {
                if (palabraAAdivinar[i] == letra)
                    palabraParcialmenteAdivinada[i] = letra;
            }
        }

        public static void AñadeLetraALetrasFalladas(char letra, StringBuilder letrasFalladas)
        {
            letrasFalladas.Append(letra);
        }

        public static bool FinDeJuego(int numFallos, int maxFallos, string palabraAAdivinar,
            string palabraParcialmenteAdivinada, out string mensajeSiFin)
        {
            mensajeSiFin = "";

            if (palabraParcialmenteAdivinada == palabraAAdivinar)
                mensajeSiFin = "ENHORABUENA LO HAS CONSEGUIDO";
            else if (numFallos >= maxFallos)
                mensajeSiFin = $"Lo siento has llegado al máximo de fallos permitido.\nLa palabra a adivinar era: {palabraAAdivinar}.";

            return mensajeSiFin != "";
        }

        public static void Jugar(string palabraAAdivinar, int maximoFallos)
        {
            palabraAAdivinar = palabraAAdivinar.ToUpperInvariant();
            StringBuilder palabraParcialmenteAdivinada = new StringBuilder(new string('_', palabraAAdivinar.Length));
            StringBuilder letrasFalladas = new StringBuilder();
            string mensajeSiFin;

            MuestraEstadoJuego(palabraParcialmenteAdivinada.ToString(), letrasFalladas.ToString());

            while (!FinDeJuego(letrasFalladas.Length, maximoFallos, palabraAAdivinar,
                palabraParcialmenteAdivinada.ToString(), out mensajeSiFin))
            {
                char letra = PideLetra(palabraParcialmenteAdivinada.ToString(), letrasFalladas.ToString());

                if (EstaLetraEnLetras(letra, palabraAAdivinar))
                    AñadeLetraALetrasPalabraAMostrar(palabraAAdivinar, letra, palabraParcialmenteAdivinada);
                else
                    AñadeLetraALetrasFalladas(letra, letrasFalladas);

                MuestraEstadoJuego(palabraParcialmenteAdivinada.ToString(), letrasFalladas.ToString());
            }

            Console.WriteLine(mensajeSiFin);
        }

        static void Main(string[] args)
        {
            string palabraAAdivinar = PidePalabraAAdivinar();
            int maximoFallos = PideMaximoFallos();
            Jugar(palabraAAdivinar, maximoFallos);
        }
    }
}
