using System.Runtime.InteropServices;

namespace Calculadora
{
    class Program
    {
        [DllImport("Suma.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Suma(int a, int b);

        static void Main(string[] args)
        {
            int resultado = Suma(4, 6);

            Console.WriteLine(resultado);
        }
    }
}