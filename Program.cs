using System;
using Sis_Card_Wallet.Menus;

namespace Sis_Card_Wallet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opc = 0;

            do
            {
                Console.Clear();

                Console.WriteLine("Minha Carteira Digital");
                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("1. ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Adicionar Cartões");

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("2. ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Listar Cartões");

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("3. ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Gerenciar Cartões");

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("4. ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Sobre o Sistema");

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("5. ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Sair");

                Console.WriteLine();
                Console.Write("Escolha a sua opção: ");

                if (!int.TryParse(Console.ReadLine(), out opc))
                {
                    opc = 0;
                }

                Console.WriteLine();

                switch (opc)
                {
                    case 1:
                        Console.WriteLine("Adicionar Cartões: em construção.");
                        AdicionarCartao.Executar();
                        break;
                        
                    case 2:
                        Console.WriteLine("Listar Cartões: em construção.");
                        ListarCartoes.Executar();
                        break;

                    case 3:
                        Console.WriteLine("Gerenciar Cartões: em construção.");
                        GerenciarCartoes.Executar();
                        break;

                    case 4:
                        Console.WriteLine("Carteira digital de estudo, com cartões fictícios.");
                        SobreSistema.Executar();
                        break;

                    case 5:
                        Console.WriteLine("Saindo...");
                        break;

                    default:
                        Console.WriteLine("Esta opção não existe!");
                        break;
                }

                if (opc != 5)
                {
                    Console.WriteLine("Pressione qualquer tecla para voltar ao menu.");
                    Console.ReadKey(true);
                }
            } while (opc != 5);

            Console.ResetColor();
        }
    }
}
