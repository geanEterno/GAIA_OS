using System;

// Gerencia a memória RAM usando uma lista encadeada de blocos (estratégia First Fit)
class GerenciadorMemoria
{
    BlocoMemoria inicio;       // primeiro bloco da memória RAM
    int memoriaTotal;          // capacidade total da RAM (ex: 50 unidades)
    int proximoId = 1;         // gera IDs sequenciais para cada alocação

    public GerenciadorMemoria(int total = 50)
    {
        memoriaTotal = total;
        // A RAM começa como um único bloco gigante totalmente livre (de 0 até total)
        inicio = new BlocoMemoria(0, memoriaTotal, true, -1);
    }

    // ===== MALLOC (FIRST FIT) =====
    // Procura o PRIMEIRO bloco livre que caiba o tamanho pedido.
    // Devolve o ID alocado, ou -1 se não houver espaço suficiente.
    public int Malloc(int tamanho)
    {
        if (tamanho <= 0) return -1;

        BlocoMemoria atual = inicio;

        while (atual != null)
        {
            // First Fit: achou o primeiro bloco livre com tamanho suficiente
            if (atual.Livre && atual.Tamanho >= tamanho)
            {
                int idAlocado = proximoId;
                proximoId++;

                // Se sobrar espaço no bloco, divide ele em dois nós:
                // [bloco ocupado com o tamanho pedido] -> [bloco livre com a sobra]
                if (atual.Tamanho > tamanho)
                {
                    BlocoMemoria sobra = new BlocoMemoria(
                        atual.Inicio + tamanho,
                        atual.Tamanho - tamanho,
                        true,
                        -1
                    );
                    sobra.Proximo = atual.Proximo;
                    atual.Proximo = sobra;
                }

                // O bloco atual passa a ficar ocupado
                atual.Tamanho = tamanho;
                atual.Livre = false;
                atual.Id = idAlocado;

                return idAlocado;
            }

            atual = atual.Proximo;
        }

        // Percorreu toda a lista e nenhum bloco livre comportou o tamanho
        return -1;
    }

    // ===== FREE (LIBERAR POR ID) =====
    // Libera o bloco ocupado pelo ID informado e junta blocos livres vizinhos (coalescência)
    public bool Free(int id)
    {
        BlocoMemoria atual = inicio;
        bool encontrou = false;

        while (atual != null)
        {
            if (!atual.Livre && atual.Id == id)
            {
                atual.Livre = true;
                atual.Id = -1;
                encontrou = true;
            }
            atual = atual.Proximo;
        }

        if (encontrou)
        {
            UnirBlocosLivres();
        }

        return encontrou;
    }

    // ===== UNIR BLOCOS LIVRES ADJACENTES =====
    // Evita que dois blocos livres vizinhos fiquem separados sem necessidade
    void UnirBlocosLivres()
    {
        BlocoMemoria atual = inicio;

        while (atual != null && atual.Proximo != null)
        {
            if (atual.Livre && atual.Proximo.Livre)
            {
                atual.Tamanho += atual.Proximo.Tamanho;
                atual.Proximo = atual.Proximo.Proximo;
                // Não avança 'atual' porque pode haver um terceiro bloco livre logo depois
            }
            else
            {
                atual = atual.Proximo;
            }
        }
    }

    // ===== SHOW (EXIBIR ESTADO VISUAL DA RAM) =====
    public string Show()
    {
        string mapa = "";
        int usado = 0;
        int livre = 0;
        int fragmentosLivres = 0;

        BlocoMemoria atual = inicio;

        while (atual != null)
        {
            if (atual.Livre)
            {
                // Cada unidade livre vira um espaço em branco dentro dos colchetes
                mapa += "[" + new string(' ', atual.Tamanho) + "] ";
                livre += atual.Tamanho;
                fragmentosLivres++;
            }
            else
            {
                // Cada unidade ocupada vira '#' (mostra também o ID no detalhe)
                mapa += $"[#{atual.Id}:" + new string('#', atual.Tamanho) + "] ";
                usado += atual.Tamanho;
            }

            atual = atual.Proximo;
        }

        string resumo = $"{mapa.Trim()}\n";
        resumo += $"Memoria total: {memoriaTotal} unidades\n";
        resumo += $"Usado: {usado} | Livre: {livre} | Fragmentos livres: {fragmentosLivres}\n";

        // Lista detalhada dos blocos para facilitar a leitura na apresentação
        resumo += "Blocos na lista encadeada:\n";
        atual = inicio;
        while (atual != null)
        {
            string status = atual.Livre ? "LIVRE" : $"OCUPADO (ID #{atual.Id})";
            resumo += $"  [Inicio: {atual.Inicio,2} | Tam: {atual.Tamanho,2}] -> {status}\n";
            atual = atual.Proximo;
        }

        return resumo;
    }
}