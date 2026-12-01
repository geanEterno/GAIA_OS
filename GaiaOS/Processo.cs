using System;

// Representa um programa/processo que compete pela CPU no Gaia OS
class Processo
{
    public int Id;               // identificador numérico único
    public string Nome;          // nome do processo (ex: "navegador.exe")
    public int Prioridade;       // quanto maior o número, maior a prioridade
    public int TempoExec;        // tempo necessário para terminar (unidades de tempo)
    public string Estado;        // "pronto", "executando" ou "finalizado"
    public int Chegada;          // ordem de chegada para desempatar prioridades iguais
    public Processo Proximo;     // ponteiro para o próximo processo na fila encadeada

    public Processo(int id, string nome, int prioridade, int tempoExec, int chegada)
    {
        Id = id;
        Nome = nome;
        Prioridade = prioridade;
        TempoExec = tempoExec;
        Estado = "pronto";
        Chegada = chegada;
        Proximo = null;
    }
}