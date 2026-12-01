using System;
using System.Collections.Generic;

// Esta classe é o molde de cada "ficha" da árvore: pode ser uma pasta ou um arquivo
class No
{
    // ===== DADOS DE CADA FICHA =====
    public string Nome;                              // nome da pasta ou do arquivo
    public bool EhPasta;                             // true = pasta, false = arquivo
    public No Pai;                                   // a pasta que está acima desta ficha
    public List<No> Filhos = new List<No>();         // o que tem dentro (só pastas usam)

    public string Extensao;                          // ex: "pdf" (só para arquivos)
    public int Tamanho;                              // tamanho do arquivo
    public DateTime DataCriacao;                     // quando a ficha foi criada

    // ===== CONSTRUTOR =====
    // roda sozinho quando eu faço "new No(...)" e já preenche os dados básicos
    public No(string nome, bool ehPasta)
    {
        Nome = nome;
        EhPasta = ehPasta;
        DataCriacao = DateTime.Now; // data e hora de agora
    }

    // ===== CAMINHO COMPLETO =====
    // sobe de pai em pai até a raiz, montando o caminho (ex: /docs/fotos)
    public string Caminho()
    {
        // se não tem pai, esta ficha é a raiz
        if (Pai == null) return "/";

        string caminho = "";
        No no = this; // "this" = esta ficha; começo por ela e vou subindo

        while (no.Pai != null)
        {
            // coloco o nome na FRENTE do que já tinha, para ficar na ordem certa
            caminho = $"/{no.Nome}{caminho}";
            no = no.Pai; // subo um nível
        }
        return caminho;
    }

    // ===== ADICIONAR FILHO =====
    // coloca uma ficha dentro desta pasta
    public void AdicionarFilho(No filho)
    {
        filho.Pai = this;  // o filho passa a saber quem é o pai
        Filhos.Add(filho); // o pai passa a ter o filho na lista
    }

    // ===== BUSCAR FILHO =====
    // procura um filho pelo nome; devolve null se não achar
    public No BuscarFilho(string nome)
    {
        foreach (No filho in Filhos)
        {
            if (filho.Nome == nome) return filho; // achei!
        }
        return null; // percorri tudo e não achei
    }

    // ===== ÁRVORE (RECURSÃO) =====
    // devolve um texto com tudo que existe dentro desta pasta, em formato de árvore
    // "recuo" são os espaços/barras da margem que mostram o nível
    public string Arvore(string recuo)
    {
        string texto = "";

        // uso "for" (e não foreach) porque preciso saber qual é o ÚLTIMO filho
        for (int i = 0; i < Filhos.Count; i++)
        {
            No filho = Filhos[i];

            // ultimo = true quando este é o último filho da lista
            bool ultimo = (i == Filhos.Count - 1);

            // "condição ? valor1 : valor2" é um if resumido:
            // se for o último usa "└── ", senão usa "├── "
            string ramo = ultimo ? "└── " : "├── ";
            string icone = filho.EhPasta ? "📁 " : "📄 ";

            texto += $"{recuo}{ramo}{icone}{filho.Nome}\n";

            // RECURSÃO: o filho monta a árvore dele e eu somo ao texto.
            // Se este era o último, não precisa da barra "│" na margem dos filhos
            string continuacao = ultimo ? "    " : "│   ";
            string novoRecuo = $"{recuo}{continuacao}";
            texto += filho.Arvore(novoRecuo);
        }

        return texto;
    }

    // ===== BUSCA POR NOME (DFS com recursão) =====
    // procura em todos os descendentes desta pasta e guarda os encontrados em "resultados"
    public void BuscarPorNome(string nome, List<No> resultados)
    {
        foreach (No filho in Filhos)
        {
            if (filho.Nome == nome) resultados.Add(filho); // achei um

            // se o filho for pasta, desço nela (recursão)
            if (filho.EhPasta) filho.BuscarPorNome(nome, resultados);
        }
    }

    // ===== BUSCA POR EXTENSÃO (DFS com recursão) =====
    public void BuscarPorExtensao(string extensao, List<No> resultados)
    {
        foreach (No filho in Filhos)
        {
            if (!filho.EhPasta && filho.Extensao == extensao) resultados.Add(filho);

            if (filho.EhPasta) filho.BuscarPorExtensao(extensao, resultados);
        }
    }
}