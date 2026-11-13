using System;
using static System.Console;

class Program
{
    static No raiz = new No("/", true);
    static No atual = raiz;

    static void Main()
    {
        bool rodando = true;
        ForegroundColor = ConsoleColor.Green;
        WriteLine("Bem-vindo ao Gaia OS!");
        //Thread.Sleep(2000);
        ResetColor();
        WriteLine("Iniciando sistema de arquivos...");
        //Thread.Sleep(2000);
        WriteLine("Sistema de arquivos inicializado com sucesso.");
        //Thread.Sleep(2000);
        WriteLine("Criando diretório raiz...");
        //Thread.Sleep(2000);
        WriteLine("Diretório raiz criado com sucesso.");
        //Thread.Sleep(2000);

        while (rodando)
        {
            ForegroundColor = ConsoleColor.Green;
            WriteLine("=== GAIA OS ===");
            ResetColor();
            WriteLine("1 - Sistema de Arquivos");
            WriteLine("0 - Sair");
            Write("Escolha: ");
            string opcao = ReadLine();

            switch (opcao)
            {
                case "1":
                    Terminal();
                    break;
                case "0":
                    WriteLine("Encerrando...");
                    Thread.Sleep(1000);
                    rodando = false;
                    break;
                default:
                    WriteLine("Opção inválida");
                    break;
            }
        }
    }

    static void Terminal()
    {
        bool noTerminal = true;

        while (noTerminal)
        {
            Write(atual.Caminho() + " > ");
            string entrada = ReadLine();

            if (string.IsNullOrWhiteSpace(entrada)) continue;

            string[] partes = entrada.Split(' ');
            string comando = partes[0];

            switch (comando)
            {
                case "pwd":
                    WriteLine(atual.Caminho());
                    break;
                case "sair":
                    noTerminal = false;
                    break;
                case "mkdir":
                    if (partes.Length < 2)
                    {
                        WriteLine("Uso: mkdir <nome>");
                        break;
                    }
                    if (atual.BuscarFilho(partes[1]) != null)
                    {
                        WriteLine("Já existe: " + partes[1]);
                        break;
                    }
                    atual.AdicionarFilho(new No(partes[1], true));
                    break;
                case "ls":
                    if (atual.Filhos.Count == 0)
                    {
                        WriteLine("(vazio)");
                        break;
                    }
                    foreach (No filho in atual.Filhos)
                    {
                        if (filho.EhPasta) WriteLine("[DIR] " + filho.Nome);
                        else WriteLine(filho.Nome);
                    }
                    break;
                default:
                    WriteLine("Comando não encontrado: " + comando);
                    break;
            }
        }
    }
}