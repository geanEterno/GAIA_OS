using System;

class ListaLogs
{
    public Log Inicio;       // primeiro log da lista
    public Log Fim;          // último log da lista
    public int Quantidade;   // quantos logs existem

    // ===== ADICIONAR (no fim da lista) =====
    // ===== ADICIONAR (hora de agora) =====
    public void Adicionar(string tipo, string mensagem)
    {
        Adicionar(DateTime.Now, tipo, mensagem);
    }

    // ===== ADICIONAR (com hora informada, usado ao carregar do disco) =====
    public void Adicionar(DateTime hora, string tipo, string mensagem)
    {
        Log novo = new Log(tipo, mensagem);
        novo.Hora = hora; // troco a hora de agora pela hora original

        if (Inicio == null)
        {
            Inicio = novo;
            Fim = novo;
        }
        else
        {
            Fim.Proximo = novo;
            Fim = novo;
        }
        Quantidade++;
    }

    // ===== FORMATAR UM LOG =====
    // transforma um log em uma linha de texto
    private string Formatar(Log item)
    {
        return "[" + item.Hora.ToString("HH:mm:ss") + "] "
             + item.Tipo.PadRight(8) + " | "
             + item.Mensagem + "\n";
    }

    // ===== MOSTRAR EM ORDEM CRONOLÓGICA =====
    public string Mostrar()
    {
        string texto = "";
        Log item = Inicio;

        while (item != null)
        {
            texto += Formatar(item);
            item = item.Proximo;
        }
        return texto;
    }

    // ===== COPIAR A LISTA PARA UM VETOR =====
    private Log[] ParaVetor()
    {
        Log[] vetor = new Log[Quantidade];
        Log item = Inicio;
        int i = 0;

        while (item != null)
        {
            vetor[i] = item;
            i++;
            item = item.Proximo;
        }
        return vetor;
    }

    // ===== MOSTRAR ORDENADO POR TIPO (INSERTION SORT) =====
    public string MostrarOrdenadoPorTipo()
    {
        Log[] vetor = ParaVetor();

        for (int i = 1; i < vetor.Length; i++)
        {
            Log chave = vetor[i];
            int j = i - 1;

            while (j >= 0 && string.Compare(vetor[j].Tipo, chave.Tipo) > 0)
            {
                vetor[j + 1] = vetor[j];
                j--;
            }
            vetor[j + 1] = chave;
        }

        string texto = "";
        foreach (Log item in vetor)
        {
            texto += Formatar(item);
        }
        return texto;
    }
}