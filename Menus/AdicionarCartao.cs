
using System;
using System.Linq;
using System.Globalization;

namespace Sis_Card_Wallet.Menus
{
    internal static class AdicionarCartao
    {
        public static void Executar()
        {
            Console.Clear();
            Console.WriteLine("=== Adicionar Cartão ===");
            Console.WriteLine();

            // Número do cartão
            Console.Write("Número do cartão: ");
            string numero = Console.ReadLine() ?? "";

            numero = numero.Replace(" ", "");

            // Nome do titular
            Console.Write("Nome impresso no cartão: ");
            string titular = Console.ReadLine() ?? "";

            // Data de validade
            Console.Write("Validade (MM/AA): ");
            string validade = Console.ReadLine() ?? "";

            // CVV: entrada descartada, não armazenar
            Console.Write("CVV (não será armazenado): ");
            string cvv = Console.ReadLine() ?? "";

            cvv = null;
            
            Console.Clear();
            Console.WriteLine("=== Resultado da Validação ===");
            Console.WriteLine();

            // Verificar formato
            if (numero.Length != 16 || !numero.All(char.IsAsciiDigit))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Número do cartão inválido!");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("Formato correto!");

                // Identificar bandeira
                string bandeira = IdentificarBandeira(numero);

                Console.WriteLine($"Bandeira: {bandeira}");

                // Validar Luhn
                if (PassaNoLuhn(numero))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Luhn: Aprovado!");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Luhn: Reprovado!");
                }

                Console.ResetColor();

                // Validar validade
                if (ValidarValidade(validade))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Validade: Válida!");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Validade: Inválida ou expirada!");
                }

                Console.ResetColor();

                Console.WriteLine();
                Console.WriteLine($"Titular: {titular}");
                Console.WriteLine($"Validade informada: {validade}");
            }

            Console.WriteLine();
            Console.WriteLine("Pressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        // ALGORITMO DE LUHN
        static bool PassaNoLuhn(string numero)
        {
            int soma = 0;
            bool dobrar = false;

            for (int i = numero.Length - 1; i >= 0; i--)
            {
                int digito = numero[i] - '0';

                if (dobrar)
                {
                    digito *= 2;

                    if (digito > 9)
                        digito -= 9;
                }

                soma += digito;
                dobrar = !dobrar;
            }

            return soma % 10 == 0;
        }

        // IDENTIFICAR BANDEIRA
        static string IdentificarBandeira(string numero)
        {
            if (numero.Length < 6)
                return "Desconhecida";

            if (EhElo(numero))
                return "Elo";

            if (numero.StartsWith("4"))
                return "Visa";

            int prefixo2 = int.Parse(numero.Substring(0, 2));

            if (prefixo2 >= 51 && prefixo2 <= 55)
                return "Mastercard";

            int prefixo6 = int.Parse(numero.Substring(0, 6));

            if (prefixo6 >= 222100 && prefixo6 <= 272099)
                return "Mastercard";

            return "Desconhecida";
        }

        // IDENTIFICAR ELO
        static bool EhElo(string numero)
        {
            string[] prefixos =
            {
                "401178", "401179",
                "431274", "438935",
                "451416", "457393",
                "457631", "457632",
                "504175", "627780",
                "636297", "636368", "636369"
            };

            foreach (string prefixo in prefixos)
            {
                if (numero.StartsWith(prefixo))
                    return true;
            }

            int bin = int.Parse(numero.Substring(0, 6));

            return
                (bin >= 506699 && bin <= 506778) ||
                (bin >= 509000 && bin <= 509999) ||
                (bin >= 650031 && bin <= 650033) ||
                (bin >= 650035 && bin <= 650051) ||
                (bin >= 650405 && bin <= 650439) ||
                (bin >= 650485 && bin <= 650538) ||
                (bin >= 650541 && bin <= 650598) ||
                (bin >= 650700 && bin <= 650718) ||
                (bin >= 650720 && bin <= 650727) ||
                (bin >= 650901 && bin <= 650920) ||
                (bin >= 651652 && bin <= 651679) ||
                (bin >= 655000 && bin <= 655019) ||
                (bin >= 655021 && bin <= 655058);
        }

        // VALIDAR DATA DE VALIDADE
        static bool ValidarValidade(string validade)
        {
            if (!DateTime.TryParseExact(
                validade,
                "MM/yy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime data))
            {
                return false;
            }

            // Considera válido até o último dia do mês informado
            DateTime ultimoDia = new DateTime(
                data.Year,
                data.Month,
                DateTime.DaysInMonth(data.Year, data.Month)
            );

            return ultimoDia >= DateTime.Today;
        }
    }
}
