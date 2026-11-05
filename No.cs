using System;
using System.Collections.Generic;
using static System.Console;

class No
{
    public string Nome;
    public bool EhPasta;
    public No Pai; 
    public List<No> Filhos = new List<No>();

    public string Extensao;
    public int Tamanho;
    public DateTime DataCriacao;
}
