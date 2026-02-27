using System.Net.Http.Headers;

namespace MetodoBusqueda
{
    class Program
    {

        static int BusquedaSecuencial(int[] arreglo, int elementoBuscado)
        {

            for (int i = 0; i < arreglo.Length; i++)
            {
                if (arreglo[i] == elementoBuscado)
                {
                    return i;
                }
            }

            return -1;
        }

        static int BusquedaBinaria(int[] arreglo, int elementoBuscado)
        {
            int izquierda = 0;
            int derecha = arreglo.Length - 1;

            while (izquierda <= derecha)
            {
                int medio = (izquierda + derecha) / 2;

                if (arreglo[medio] == elementoBuscado)
                {
                    return medio;
                }

                else if (elementoBuscado < arreglo[medio])
                {
                    derecha = medio - 1;
                }

                else
                {
                    izquierda = medio + 1;
                }
            }

            return -1;
        }


        static void Main(string[] args)
        {
            Console.WriteLine("MÉTODO DE BÚSQUEDA");

            int[] numeros = { 2, 5, 8, 12, 16, 23, 38, 45, 56, 67, 78 };

            Console.WriteLine("Arreglo: ");
            foreach (int num in numeros)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine("\n");

            int buscar = 23;


            // === BÚSQUEDA SECUENCIAL ===
            Console.WriteLine($"--- Búsqueda Secuencial del número {buscar} ---");
            int resultadoSecuencial = BusquedaSecuencial(numeros, buscar);

            if (resultadoSecuencial != -1)
            {
                Console.WriteLine($"✓ Elemento {buscar} encontrado en la posición {resultadoSecuencial}");
            }
            else
            {
                Console.WriteLine($"✗ Elemento {buscar} NO encontrado");
            }


            // === BÚSQUEDA BINARIA ===
            Console.WriteLine($"\n--- Búsqueda Binaria del número {buscar} ---");
            int resultadoBinaria = BusquedaBinaria(numeros, buscar);

            if (resultadoBinaria != -1)
            {
                Console.WriteLine($"✓ Elemento {buscar} encontrado en la posición {resultadoBinaria}");
            }
            else
            {
                Console.WriteLine($"✗ Elemento {buscar} NO encontrado");
            }


            // === PRUEBA CON ELEMENTO QUE NO EXISTE ===
            Console.WriteLine("\n--- Búsqueda de elemento que NO existe (24) ---");
            int noExiste = 24;

            int resultadoSeq = BusquedaSecuencial(numeros, noExiste);
            int resultadoBin = BusquedaBinaria(numeros, noExiste);

            Console.WriteLine($"Búsqueda Secuencial: {(resultadoSeq == -1 ? "No encontrado" : "Encontrado")}");
            Console.WriteLine($"Búsqueda Binaria: {(resultadoBin == -1 ? "No encontrado" : "Encontrado")}");

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();

        }
    }
}
