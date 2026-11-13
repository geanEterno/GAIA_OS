using System;
using System.Collections.Generic;

class No
{
    public string Nome;
    public bool EhPasta;
    public No Pai;
    public List<No> Filhos = new List<No>();

    public string Extensao;
    public int Tamanho;
    public DateTime DataCriacao;


    public No(string nome, bool ehPasta)
    {
        Nome = nome;
        EhPasta = ehPasta;
        DataCriacao = DateTime.Now;
    }
    public string Caminho()
    {
        if (Pai == null) return "/";

        string caminho = "";
        No no = this;
        while (no.Pai != null)
        {
            caminho = "/" + no.Nome + caminho;
            no = no.Pai;
        }
        return caminho;
    }

    public void AdicionarFilho(No filho)
    {
        filho.Pai = this;
        Filhos.Add(filho);
    }

    public No BuscarFilho(string nome)
    {
        foreach (No filho in Filhos)
        {
            if (filho.Nome == nome) return filho;
        }
        return null;
    }

}
