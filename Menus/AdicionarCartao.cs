using System;
using System.Linq;
using System.Globalization;

namespace Sis_Card_Wallet.Menus
{
    internal static class AdicionarCartao
    {
        private readonly record struct FaixaBin(int Inicio, int Fim);

        private static readonly string[] PrefixosEloExatos =
        [
            "401178", "401179",
            "431274", "438935",
            "451416", "457393",
            "457631", "457632",
            "504175", "627780",
            "636297", "636368", "636369"
        ];

        private static readonly FaixaBin[] FaixasElo =
        [
            new(506699, 506778),
            new(509000, 509999),
            new(650031, 650033),
            new(650035, 650051),
            new(650405, 650439),
            new(650485, 650538),
            new(650541, 650598),
            new(650700, 650718),
            new(650720, 650727),
            new(650901, 650920),
            new(651652, 651679),
            new(655000, 655019),
            new(655021, 655058)
        ];

        public static void Executar()
        {
            Console.Clear();
            Console.WriteLine("=== Adicionar Cartão ===");
            Console.WriteLine();

            // Número do cartão
            Console.Write("Número do cartão: ");
            string numero = Console.ReadLine() ?? "";

            numero = numero.Replace(" ", "").Replace("-", "");

            // Nome do titular
            Console.Write("Nome impresso no cartão: ");
            string titular = Console.ReadLine() ?? "";

            // Data de validade
            Console.Write("Validade (MM/AA): ");
            string validade = Console.ReadLine() ?? "";

            // CVV: entrada descartada, não armazenar
            Console.Write("CVV (não será armazenado): ");
            string? cvv = Console.ReadLine();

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
            if (numero.Length < 6 || !numero.All(char.IsAsciiDigit))
                return "Desconhecida";

            // Elo antes de Visa porque há BINs Elo iniciados em 4 (ex.: 401178, 431274...)
            if (EhElo(numero))
                return "Elo";

            if (numero.StartsWith("4", StringComparison.Ordinal))
                return "Visa";

            if (int.TryParse(numero.AsSpan(0, 2), out int prefixo2) &&
                prefixo2 is >= 51 and <= 55)
                return "Mastercard";

            if (int.TryParse(numero.AsSpan(0, 6), out int prefixo6) &&
                prefixo6 is >= 222100 and <= 272099)
                return "Mastercard";

            return "Desconhecida";
        }

        // IDENTIFICAR ELO
        static bool EhElo(string numero)
        {
            if (numero.Length < 6 || !numero.All(char.IsAsciiDigit))
                return false;

            foreach (string prefixo in PrefixosEloExatos)
            {
                if (numero.StartsWith(prefixo, StringComparison.Ordinal))
                    return true;
            }

            if (!int.TryParse(numero.AsSpan(0, 6), out int bin))
                return false;

            foreach (FaixaBin faixa in FaixasElo)
            {
                if (bin >= faixa.Inicio && bin <= faixa.Fim)
                    return true;
            }

            return false;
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
