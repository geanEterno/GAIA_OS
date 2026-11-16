using System;
using System.Collections.Generic;
using System.IO;

// Cuida de salvar e carregar os dados do Gaia OS em arquivos de texto
static class Disco
{
    const string Pasta = "dados";
    const string ArqArvore = "dados/arvore.txt";
    const string ArqLogs = "dados/logs.txt";

    // ===== SALVAR =====
    public static void Salvar(No raiz, ListaLogs logs)
    {
        Directory.CreateDirectory(Pasta);

        // árvore: uma linha por item (a raiz não é salva, ela sempre existe)
        List<string> linhas = new List<string>();
        SalvarNo(raiz, 1, linhas);
        File.WriteAllLines(ArqArvore, linhas);

        // logs: uma linha por log, percorrendo a lista encadeada
        List<string> linhasLogs = new List<string>();
        Log item = logs.Inicio;
        while (item != null)
        {
            linhasLogs.Add(item.Hora.ToString("yyyy-MM-dd HH:mm:ss") + ";" + item.Tipo + ";" + item.Mensagem);
            item = item.Proximo;
        }
        File.WriteAllLines(ArqLogs, linhasLogs);
    }

    // recursão: grava os filhos de uma pasta e, se o filho for pasta, os filhos dele
    static void SalvarNo(No pasta, int profundidade, List<string> linhas)
    {
        foreach (No filho in pasta.Filhos)
        {
            string tipo = "A"; // A = arquivo
            if (filho.EhPasta) tipo = "D"; // D = diretório (pasta)

            linhas.Add(profundidade + ";" + tipo + ";" + filho.Nome + ";" + filho.Extensao + ";"
                     + filho.Tamanho + ";" + filho.DataCriacao.ToString("yyyy-MM-dd HH:mm:ss"));

            if (filho.EhPasta) SalvarNo(filho, profundidade + 1, linhas);
        }
    }

    // ===== CARREGAR =====
    // devolve true se encontrou dados salvos
    public static bool Carregar(No raiz, ListaLogs logs)
    {
        if (!File.Exists(ArqArvore)) return false;

        // ancestrais[n] guarda a última pasta lida na profundidade n
        No[] ancestrais = new No[100];
        ancestrais[0] = raiz;

        foreach (string linha in File.ReadAllLines(ArqArvore))
        {
            string[] c = linha.Split(';');
            int profundidade = int.Parse(c[0]);

            No filho = new No(c[2], c[1] == "D");
            filho.Extensao = c[3];
            filho.Tamanho = int.Parse(c[4]);
            filho.DataCriacao = DateTime.Parse(c[5]);

            ancestrais[profundidade - 1].AdicionarFilho(filho); // o pai está um nível acima
            ancestrais[profundidade] = filho;
        }

        if (File.Exists(ArqLogs))
        {
            foreach (string linha in File.ReadAllLines(ArqLogs))
            {
                string[] c = linha.Split(';', 3); // no máximo 3 partes
                logs.Adicionar(DateTime.Parse(c[0]), c[1], c[2]);
            }
        }

        return true;
    }
}