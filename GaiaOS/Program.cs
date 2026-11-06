using System;
using static System.Console;

class Program
{
    static void Main()
    {
        bool rodando = true;
        No raiz = new No("/", true);
        ForegroundColor = ConsoleColor.Green; 
        WriteLine("Bem-vindo ao Gaia OS!");
        Thread.Sleep(2000);
        ResetColor();
        WriteLine("Iniciando sistema de arquivos...");
        Thread.Sleep(2000);
        WriteLine("Sistema de arquivos inicializado com sucesso.");
        Thread.Sleep(2000);
        WriteLine("Criando diretório raiz...");
        Thread.Sleep(2000);
        WriteLine("Diretório raiz criado com sucesso.");
        Thread.Sleep(2000);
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
                WriteLine("Em breve");
                break;
                case "0":
                WriteLine("Encerrando...");
                Thread.Sleep(1000);
                rodando = false;
                break;
                default:
                WriteLine("Opção Invalida");
                break;  

            }
        }
    }
}