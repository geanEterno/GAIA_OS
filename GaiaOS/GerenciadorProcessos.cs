using System;
using System.Collections.Generic;
using System.Threading;

// Gerencia a fila de prioridade dos processos e a simulação da CPU (não preemptiva)
class GerenciadorProcessos
{
    Processo inicio;             // início da fila de prontos (maior prioridade)
    int proximoId = 1;           // gera IDs sequenciais (1, 2, 3...)
    int contadorChegada = 0;     // controla a ordem de chegada para desempate
    public int Relogio = 0;      // relógio global do sistema (unidades de tempo)

    // Histórico de processos já finalizados
    public List<Processo> Finalizados = new List<Processo>();

    // ===== CRIAR E INSERIR NA FILA DE PRIORIDADE =====
    // Insere já ordenado: maior prioridade na frente; empate fica depois (FIFO)
    public Processo Criar(string nome, int prioridade, int tempoExec)
    {
        Processo novo = new Processo(proximoId, nome, prioridade, tempoExec, contadorChegada);
        proximoId++;
        contadorChegada++;

        // Caso 1: fila vazia ou o novo tem prioridade ESTRITAMENTE MAIOR que o primeiro
        if (inicio == null || novo.Prioridade > inicio.Prioridade)
        {
            novo.Proximo = inicio;
            inicio = novo;
            return novo;
        }

        // Caso 2: percorre até achar onde inserir
        // Usando ">=" garantimos que prioridades iguais fiquem DEPOIS (ordem de chegada)
        Processo atual = inicio;
        while (atual.Proximo != null && atual.Proximo.Prioridade >= novo.Prioridade)
        {
            atual = atual.Proximo;
        }

        novo.Proximo = atual.Proximo;
        atual.Proximo = novo;

        return novo;
    }

    // ===== EXECUTAR O PRÓXIMO DA FILA (NÃO PREEMPTIVO) =====
    // Pega o processo de maior prioridade, executa até o fim e registra no histórico
    public Processo ExecutarProximo(ListaLogs logs)
    {
        if (inicio == null) return null;

        // Remove da cabeça da fila
        Processo proc = inicio;
        inicio = inicio.Proximo;
        proc.Proximo = null;

        proc.Estado = "executando";
        Console.WriteLine($"\n▶ Executando Processo #{proc.Id} ({proc.Nome}) | Prioridade: {proc.Prioridade} | Tempo: {proc.TempoExec}");

        // Simula o relógio da CPU avançando unidade por unidade
        for (int t = 1; t <= proc.TempoExec; t++)
        {
            Relogio++;
            Console.WriteLine($"  [Relógio: {Relogio}] {proc.Nome} executando ({t}/{proc.TempoExec})...");
            Thread.Sleep(400); // pausa curta para visualizar o relógio andando
        }

        proc.Estado = "finalizado";
        Finalizados.Add(proc);
        logs.Adicionar("PROCESSO", $"Processo #{proc.Id} ({proc.Nome}) finalizado no relógio {Relogio}");

        return proc;
    }

    // ===== EXECUTAR TODOS OS PROCESSOS DA FILA =====
    public int ExecutarTodos(ListaLogs logs)
    {
        int total = 0;
        while (inicio != null)
        {
            ExecutarProximo(logs);
            total++;
        }
        return total;
    }

    // ===== EXIBIR A FILA DE PRONTOS =====
    public string MostrarFila()
    {
        if (inicio == null) return "Fila de prontos: (vazia)\n";

        string texto = "Fila de prontos (ordenada por prioridade):\n";
        Processo atual = inicio;
        while (atual != null)
        {
            texto += $"  #{atual.Id} {atual.Nome} | Prioridade: {atual.Prioridade} | Tempo: {atual.TempoExec} | Estado: {atual.Estado}\n";
            atual = atual.Proximo;
        }
        return texto;
    }

    // ===== EXIBIR HISTÓRICO DE FINALIZADOS =====
    public string MostrarHistorico()
    {
        if (Finalizados.Count == 0) return "Nenhum processo finalizado ainda.\n";

        string texto = "Histórico de processos finalizados:\n";
        foreach (Processo p in Finalizados)
        {
            texto += $"  #{p.Id} {p.Nome} | Prioridade: {p.Prioridade} | Tempo: {p.TempoExec} | Estado: {p.Estado}\n";
        }
        return texto;
    }
}