using System;

// Representa um nó (bloco) da lista encadeada que simula a memória RAM
class BlocoMemoria
{
    public int Inicio;               // endereço inicial do bloco na RAM
    public int Tamanho;              // quantidade de unidades de memória do bloco
    public bool Livre;               // true = espaço livre, false = ocupado por um processo
    public int Id;                   // ID do processo dono do bloco (-1 se estiver livre)
    public BlocoMemoria Proximo;     // ponteiro para o próximo bloco da lista encadeada

    public BlocoMemoria(int inicio, int tamanho, bool livre, int id)
    {
        Inicio = inicio;
        Tamanho = tamanho;
        Livre = livre;
        Id = id;
        Proximo = null;
    }
}