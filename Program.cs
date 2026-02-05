using System;

namespace aula01
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("Qual operação você deseja fazer?");
            Console.WriteLine("1 - Adição");
            Console.WriteLine("2 - Subtração");
            Console.WriteLine("3 - Divisão");
            Console.WriteLine("4 - Multiplicação");

            int operacao = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite o primeiro número:");
            int num01 = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite o segundo número:");
            int num02 = int.Parse(Console.ReadLine());

            int resultado = 0;

            switch (operacao)
            {
                case 1:
                    resultado = adicao(num01, num02);
                    break;

                case 2:
                    resultado = subtracao(num01, num02);
                    break;

                case 3:
                    resultado = divisao(num01, num02);
                    break;

                case 4:
                    resultado = multiplicacao(num01, num02);
                    break;

                default:
                    Console.WriteLine("Número inválido, digite outro número");
                    return;
            }

            Console.WriteLine(
                "O resultado da operação entre {0} e {1} é: {2}",
                num01, num02, resultado
            );
        }

        public static int adicao(int numero1, int numero2)
        {
            return numero1 + numero2;
        }

        public static int subtracao(int numero1, int numero2)
        {
            return numero1 - numero2;
        }

        public static int divisao(int numero1, int numero2)
        {
            return numero1 / numero2;
        }

        public static int multiplicacao(int numero1, int numero2)
        {
            return numero1 * numero2;
        }
    }
}
