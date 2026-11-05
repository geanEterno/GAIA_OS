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
}
