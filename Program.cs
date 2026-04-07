using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();

            // Menu fixo (Heurística #6)
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== TERMINAL DE SUPORTE ===");
            Console.WriteLine("1 - Pingar IP");
            Console.WriteLine("2 - Reiniciar Servidor");
            Console.WriteLine("3 - Formatar Unidade");
            Console.WriteLine("? - Ajuda");
            Console.WriteLine("0 - Sair");
            Console.ResetColor();

            Console.Write("\nEscolha uma opção: ");
            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    PingIP();
                    break;

                case "2":
                    ReiniciarServidor();
                    break;

                case "3":
                    FormatarUnidade();
                    break;

                case "?":
                    MostrarAjuda();
                    break;

                case "0":
                    return;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Comando inválido!");
                    Console.ResetColor();
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void PingIP()
    {
        Console.Clear();
        Console.WriteLine("=== PINGAR IP ===");

        Console.Write("Digite o IP: ");
        string ip = Console.ReadLine();

        // Validação do IP (Prevenção de erro)
        if (!Regex.IsMatch(ip, @"^\d{1,3}(\.\d{1,3}){3}$"))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("IP inválido! Use o formato: xxx.xxx.xxx.xxx");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Pingando {ip}... Sucesso!");
            Console.ResetColor();
        }

        Console.ReadKey();
    }

    static void ReiniciarServidor()
    {
        Console.Clear();
        Console.WriteLine("=== REINICIAR SERVIDOR ===");

        // Confirmação (Heurística #5)
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("Tem certeza? (sim/nao): ");
        Console.ResetColor();

        string resposta = Console.ReadLine().ToLower();

        if (resposta == "sim")
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Servidor reiniciado com sucesso!");
        }
        else
        {
            Console.WriteLine("Operação cancelada.");
        }

        Console.ResetColor();
        Console.ReadKey();
    }

    static void FormatarUnidade()
    {
        Console.Clear();

        // Alerta forte (cores)
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("=== ATENÇÃO: FORMATAR UNIDADE ===");
        Console.WriteLine("ESSA AÇÃO APAGARÁ TODOS OS DADOS!");
        Console.ResetColor();

        // Confirmação extra (Heurística #5)
        Console.Write("Digite 'FORMATAR' para confirmar: ");
        string confirmacao = Console.ReadLine();

        if (confirmacao == "FORMATAR")
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Unidade formatada com sucesso!");
        }
        else
        {
            Console.WriteLine("Operação cancelada.");
        }

        Console.ResetColor();
        Console.ReadKey();
    }

    static void MostrarAjuda()
    {
        Console.Clear();

        // Heurística #10
        Console.WriteLine("=== AJUDA ===");
        Console.WriteLine("1 - Pingar IP: testa conexão com um endereço IP");
        Console.WriteLine("2 - Reiniciar Servidor: reinicia o sistema");
        Console.WriteLine("3 - Formatar Unidade: apaga todos os dados");
        Console.WriteLine("? - Mostra esta ajuda");
        Console.WriteLine("0 - Sair");

        Console.ReadKey();
    }
}
