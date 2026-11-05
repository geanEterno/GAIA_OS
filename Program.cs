using System;
using static System.Console;

class Program
{
    static void Main()
    {
        bool rodando = true;
        while (rodando)
        {
            WriteLine("=== GAIA OS ===");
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