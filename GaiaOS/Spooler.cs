using System;
using System.Collections.Generic;

// O gerenciador de impressão: três filas, uma para cada prioridade
class Spooler
{
    // Queue = fila (FIFO): o primeiro que entra é o primeiro que sai
    Queue<Documento> urgentes = new Queue<Documento>();
    Queue<Documento> normais = new Queue<Documento>();
    Queue<Documento> baixas = new Queue<Documento>();

    public List<Documento> Impressos = new List<Documento>(); // na ordem em que foram impressos
    public int TempoTotal;                                    // soma das páginas impressas

    // quantos documentos foram enviados em cada prioridade
    public int EnviadosUrgentes;
    public int EnviadosNormais;
    public int EnviadosBaixas;

    int proximoId = 1;   // o id do próximo documento
    int chegada = 0;     // contador da ordem de chegada

    // ===== ENVIAR UM DOCUMENTO PARA A FILA =====
    public Documento Enviar(string arquivo, int paginas, string prioridade)
    {
        Documento doc = new Documento(proximoId, arquivo, paginas, prioridade, chegada);
        proximoId++;
        chegada++;

        if (prioridade == "urgente")
        {
            urgentes.Enqueue(doc);   // Enqueue = entra no fim da fila
            EnviadosUrgentes++;
        }
        else if (prioridade == "normal")
        {
            normais.Enqueue(doc);
            EnviadosNormais++;
        }
        else
        {
            baixas.Enqueue(doc);
            EnviadosBaixas++;
        }
        return doc;
    }

    // ===== QUANTOS AINDA ESTÃO NA FILA =====
    public int Pendentes()
    {
        return urgentes.Count + normais.Count + baixas.Count;
    }

    // ===== IMPRIMIR O PRÓXIMO =====
    // urgente primeiro, depois normal, depois baixa; devolve null se tudo estiver vazio
    public Documento ImprimirProximo()
    {
        Documento doc = null;

        if (urgentes.Count > 0) doc = urgentes.Dequeue();      // Dequeue = sai do começo da fila
        else if (normais.Count > 0) doc = normais.Dequeue();
        else if (baixas.Count > 0) doc = baixas.Dequeue();

        if (doc == null) return null;

        Impressos.Add(doc);
        TempoTotal += doc.Paginas;   // 1 unidade de tempo por página
        return doc;
    }

    // ===== TEXTOS PARA MOSTRAR =====
    string Descrever(Documento d)
    {
        return "#" + d.Id + " " + d.Arquivo + " (" + d.Paginas + " págs)";
    }

    string MostrarUmaFila(string titulo, Queue<Documento> fila)
    {
        string texto = titulo + ":\n";
        if (fila.Count == 0) texto += "  (vazia)\n";

        foreach (Documento d in fila)   // percorre a fila sem tirar ninguém dela
        {
            texto += "  " + Descrever(d) + "\n";
        }
        return texto;
    }

    public string MostrarFila()
    {
        return MostrarUmaFila("URGENTE", urgentes)
             + MostrarUmaFila("NORMAL", normais)
             + MostrarUmaFila("BAIXA", baixas);
    }

    // ===== RELATÓRIO FINAL =====
    public string Relatorio()
    {
        string texto = "Ordem de impressão:\n";
        if (Impressos.Count == 0) texto += "  (nenhum documento impresso)\n";

        int n = 1;
        foreach (Documento d in Impressos)
        {
            texto += "  " + n + ". " + Descrever(d) + " [" + d.Prioridade + "]\n";
            n++;
        }

        texto += "Tempo total de impressão: " + TempoTotal + " unidades (1 por página)\n";
        texto += "Enviados por prioridade: urgente " + EnviadosUrgentes
               + " | normal " + EnviadosNormais
               + " | baixa " + EnviadosBaixas + "\n";

        texto += "Ainda na fila:\n";
        if (Pendentes() == 0) texto += "  (nenhum)\n";
        else texto += MostrarFila();

        return texto;
    }
}