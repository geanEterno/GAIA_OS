using System;
using static System.Console;
using System.Collections.Generic;
using System.Threading;

class Program
{
    // ===== DADOS DO SISTEMA =====
    // raiz: a pasta principal "/" (o começo da árvore)
    static No raiz = new No("/", true);

    // atual: a pasta onde o usuário está agora (começa na raiz)
    static No atual = raiz;

    // logs: a lista encadeada com o histórico de tudo que acontece no sistema
    static ListaLogs logs = new ListaLogs();

    // spooler: o gerenciador da fila de impressão
    static Spooler spooler = new Spooler();

    // processos: o gerenciador da fila de processos da CPU
    static GerenciadorProcessos processos = new GerenciadorProcessos();

    // memoria: o gerenciador da memória RAM (50 unidades)
    static GerenciadorMemoria memoria = new GerenciadorMemoria(50);

    // guarda quantos logs já estavam gravados no disco no último salvamento
    static int ultimoLogSalvo = 0;

    // ===== PONTO DE PARTIDA =====
    // o programa sempre começa executando o Main
    static void Main()
    {
        // para os acentos e os desenhos aparecerem certo no terminal
        OutputEncoding = System.Text.Encoding.UTF8;

        bool rodando = true; // enquanto for true, o menu continua aparecendo

        Banner();

        // carrega os dados salvos da última vez (true = achou dados no disco)
        bool carregou = Disco.Carregar(raiz, logs);
        logs.Adicionar("SISTEMA", "Gaia OS iniciado");
        ultimoLogSalvo = logs.Quantidade;

        // mensagens de inicialização (efeito de "sistema ligando")
        WriteLine("Iniciando sistema de arquivos...");
        Thread.Sleep(800);
        Sucesso("Sistema de arquivos inicializado.");
        Thread.Sleep(800);
        WriteLine("Criando diretório raiz...");
        Thread.Sleep(800);
        Sucesso("Diretório raiz criado.");
        Thread.Sleep(800);
        if (carregou)
        {
            Sucesso("Dados anteriores carregados do disco.");
            Thread.Sleep(800);
        }
        WriteLine();

        // ===== MENU PRINCIPAL =====
        while (rodando)
        {
            MostrarMenu();
            Write("Escolha: ");
            string opcao = ReadLine(); // lê o que o usuário digitou

            // o switch compara a opção com cada case
            switch (opcao)
            {
                case "1":
                    Terminal(); // entra no terminal de comandos
                    break;
                case "2":
                    // salva a árvore e os logs em arquivos na pasta "dados"
                    logs.Adicionar("SISTEMA", "Estado do sistema salvo");
                    Disco.Salvar(raiz, logs);
                    ultimoLogSalvo = logs.Quantidade;
                    Sucesso("Estado salvo em disco.");
                    break;
                case "3":
                    TerminalImpressao(); // entra no gerenciador de impressão
                    break;
                case "4":
                    TerminalProcessos(); // entra no gerenciador de processos
                    break;
                case "5":
                    TerminalMemoria(); // entra no gerenciador de memória
                    break;
                case "6":
                    MenuLogsRelatorios(); // exibe logs ordenados e relatórios consolidados
                    break;
                case "0":
                    {
                        if (logs.Quantidade != ultimoLogSalvo)
                        {
                            ForegroundColor = ConsoleColor.Yellow;
                            Write("Existem alterações não salvas. Tem certeza que deseja encerrar sem salvar? (s/n): ");
                            ResetColor();

                            string resp = (ReadLine() ?? "").Trim().ToLower();

                            if (resp != "s" && resp != "sim")
                            {
                                WriteLine("Retornando ao menu principal...");
                                break;
                            }
                        }

                        WriteLine("Encerrando o Gaia OS...");
                        Thread.Sleep(1000);
                        rodando = false; // faz o while parar
                        break;
                    }
                default:
                    Erro("Opção inválida");
                    break;
            }
        }
    }

    // ===== TERMINAL DO GAIA OS =====
    // aqui o usuário digita os comandos (pwd, mkdir, ls...) até digitar "sair"
    static void Terminal()
    {
        bool noTerminal = true; // controla o laço do terminal

        LinhaDupla();
        WriteLine(" Terminal do Gaia OS | digite 'ajuda' para ver os comandos");
        LinhaDupla();

        while (noTerminal)
        {
            // prompt: mostra a pasta atual em ciano, depois " > "
            ForegroundColor = ConsoleColor.Cyan;
            Write(atual.Caminho());
            ResetColor();
            Write(" > ");

            string entrada = ReadLine(); // lê a linha digitada

            // se só apertou Enter, volta para o começo do laço
            if (string.IsNullOrWhiteSpace(entrada)) continue;

            // separo o texto nos espaços: "mkdir docs" vira ["mkdir", "docs"]
            string[] partes = entrada.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string comando = partes[0]; // a primeira palavra é o comando

            switch (comando)
            {
                // pwd: mostra o caminho da pasta atual
                case "pwd":
                    WriteLine(atual.Caminho());
                    break;

                // ajuda: lista os comandos
                case "ajuda":
                    Ajuda();
                    break;

                // sair: encerra o laço e volta para o menu
                case "sair":
                    WriteLine("Voltando ao menu...");
                    noTerminal = false;
                    break;

                // mkdir <nome1> [nome2] ...: cria uma ou mais pastas de uma vez
                case "mkdir":
                    {
                        if (partes.Length < 2)
                        {
                            Erro("Uso: mkdir <nome1> [nome2] ...");
                            break;
                        }

                        for (int i = 1; i < partes.Length; i++)
                        {
                            string nome = partes[i];
                            if (atual.BuscarFilho(nome) != null)
                            {
                                Erro($"Já existe: {nome}");
                            }
                            else
                            {
                                atual.AdicionarFilho(new No(nome, true)); // true = pasta
                                Sucesso($"Pasta criada: {nome}");
                                logs.Adicionar("ARQUIVO", $"Pasta criada: {nome} em {atual.Caminho()}");
                            }
                        }
                        break;
                    }

                // ls: lista o que tem na pasta atual
                case "ls":
                    if (atual.Filhos.Count == 0)
                    {
                        WriteLine("(vazio)");
                        break;
                    }
                    foreach (No filho in atual.Filhos)
                    {
                        if (filho.EhPasta)
                        {
                            ForegroundColor = ConsoleColor.Yellow; // pastas em amarelo
                            WriteLine($"📁 {filho.Nome}");
                            ResetColor();
                        }
                        else
                        {
                            WriteLine($"📄 {filho.Nome}");
                        }
                    }
                    break;

                // cd <pasta>: muda de pasta (cd .. sobe, cd / volta à raiz)
                case "cd":
                    {
                        if (partes.Length < 2)
                        {
                            Erro("Uso: cd <pasta>");
                            break;
                        }

                        // ".." = subir um nível (a raiz não tem pai, então não faz nada nela)
                        if (partes[1] == "..")
                        {
                            if (atual.Pai != null) atual = atual.Pai;
                            break;
                        }

                        // "/" = voltar direto para a raiz
                        if (partes[1] == "/")
                        {
                            atual = raiz;
                            break;
                        }

                        // procuro a pasta entre os filhos da pasta atual
                        No destino = atual.BuscarFilho(partes[1]);

                        if (destino == null)
                            Erro($"Pasta não encontrada: {partes[1]}");
                        else if (!destino.EhPasta) // o ! significa "não"
                            Erro($"Não é uma pasta: {partes[1]}");
                        else
                            atual = destino; // agora a pasta atual é o destino

                        break;
                    }

                // touch <nome1> [tamanho | nome2 ...]: cria um ou mais arquivos
                case "touch":
                    {
                        if (partes.Length < 2)
                        {
                            Erro("Uso: touch <nome> [tamanho]  ou  touch <arq1> <arq2> ...");
                            break;
                        }

                        // Caso clássico: touch relatorio.pdf 10
                        if (partes.Length == 3 && int.TryParse(partes[2], out int tamUnico))
                        {
                            CriarArquivoNo(partes[1], tamUnico);
                            break;
                        }

                        // Caso múltiplo: touch a.txt b.txt c.txt
                        for (int i = 1; i < partes.Length; i++)
                        {
                            CriarArquivoNo(partes[i], 1);
                        }
                        break;
                    }

                // rm <nome1> [nome2] ... ou rm *: remove múltiplos itens ou limpa a pasta atual
                case "rm":
                    {
                        if (partes.Length < 2)
                        {
                            Erro("Uso: rm <nome1> [nome2] ...  ou  rm *");
                            break;
                        }

                        if (partes[1] == "*")
                        {
                            if (atual.Filhos.Count == 0)
                            {
                                WriteLine("(pasta já está vazia)");
                                break;
                            }

                            int qtd = atual.Filhos.Count;
                            atual.Filhos.Clear();
                            Sucesso($"Todos os {qtd} item(ns) removidos de {atual.Caminho()}");
                            logs.Adicionar("ARQUIVO", $"Removidos todos os {qtd} item(ns) de {atual.Caminho()}");
                            break;
                        }

                        for (int i = 1; i < partes.Length; i++)
                        {
                            string nome = partes[i];
                            No alvo = atual.BuscarFilho(nome);

                            if (alvo == null)
                            {
                                Erro($"Não encontrado: {nome}");
                            }
                            else
                            {
                                atual.Filhos.Remove(alvo);
                                Sucesso($"Removido: {nome}");
                                logs.Adicionar("ARQUIVO", $"Removido: {nome} de {atual.Caminho()}");
                            }
                        }
                        break;
                    }

                // tree: mostra a árvore a partir da pasta atual
                case "tree":
                    WriteLine($"📁 {atual.Caminho()}");
                    Write(atual.Arvore("")); // começa sem recuo
                    break;

                // logs: mostra o histórico (use "logs tipo" para ordenar por tipo)
                case "logs":
                    if (logs.Quantidade == 0)
                    {
                        WriteLine("(nenhum log)");
                        break;
                    }

                    if (partes.Length >= 2 && partes[1] == "tipo")
                        Write(logs.MostrarOrdenadoPorTipo());
                    else
                        Write(logs.Mostrar());
                    break;

                // find <nome> | find -e <extensao>: busca a partir da pasta atual
                case "find":
                    {
                        if (partes.Length < 2)
                        {
                            Erro("Uso: find <nome>  ou  find -e <extensao>");
                            break;
                        }

                        List<No> achados = new List<No>();

                        if (partes[1] == "-e")
                        {
                            if (partes.Length < 3)
                            {
                                Erro("Uso: find -e <extensao>");
                                break;
                            }
                            atual.BuscarPorExtensao(partes[2], achados);
                            logs.Adicionar("BUSCA", $"Busca por extensao: {partes[2]} ({achados.Count} resultado(s))");
                        }
                        else
                        {
                            atual.BuscarPorNome(partes[1], achados);
                            logs.Adicionar("BUSCA", $"Busca por nome: {partes[1]} ({achados.Count} resultado(s))");
                        }

                        if (achados.Count == 0)
                        {
                            WriteLine("Nenhum resultado.");
                            break;
                        }

                        foreach (No no in achados)
                        {
                            WriteLine(no.Caminho());
                        }
                        break;
                    }

                // qualquer outra coisa é comando desconhecido
                default:
                    Erro($"Comando não encontrado: {comando}");
                    break;
            }
        }
    }

    // método auxiliar para criar um arquivo na pasta atual
    static void CriarArquivoNo(string nome, int tamanho)
    {
        if (atual.BuscarFilho(nome) != null)
        {
            Erro($"Já existe: {nome}");
            return;
        }

        No arquivo = new No(nome, false); // false = arquivo
        int ponto = nome.LastIndexOf('.');
        if (ponto > 0) arquivo.Extensao = nome.Substring(ponto + 1);
        arquivo.Tamanho = tamanho > 0 ? tamanho : 1;

        atual.AdicionarFilho(arquivo);
        Sucesso($"Arquivo criado: {nome}");
        logs.Adicionar("ARQUIVO", $"Arquivo criado: {nome} em {atual.Caminho()}");
    }

    // ===== GERENCIADOR DE IMPRESSÃO =====
    // um mini terminal só para os comandos da impressora
    static void TerminalImpressao()
    {
        bool noSpooler = true;

        LinhaDupla();
        WriteLine(" Gerenciador de Impressão | digite 'ajuda' para ver os comandos");
        LinhaDupla();

        while (noSpooler)
        {
            ForegroundColor = ConsoleColor.Magenta;
            Write("impressao");
            ResetColor();
            Write(" > ");

            string entrada = ReadLine();
            if (string.IsNullOrWhiteSpace(entrada)) continue;

            string[] partes = entrada.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string comando = partes[0];

            switch (comando)
            {
                case "ajuda":
                    AjudaImpressao();
                    break;

                case "sair":
                    noSpooler = false;
                    break;

                // enviar <arquivo> <paginas> <urgente|normal|baixa>
                case "enviar":
                    {
                        if (partes.Length < 4)
                        {
                            Erro("Uso: enviar <arquivo> <paginas> <urgente|normal|baixa>");
                            break;
                        }

                        // páginas precisa ser um número maior que zero
                        if (!int.TryParse(partes[2], out int paginas) || paginas <= 0)
                        {
                            Erro($"Número de páginas inválido: {partes[2]}");
                            break;
                        }

                        // prioridade precisa ser uma das três
                        string prioridade = partes[3].ToLower();
                        if (prioridade != "urgente" && prioridade != "normal" && prioridade != "baixa")
                        {
                            Erro("Prioridade inválida (use urgente, normal ou baixa)");
                            break;
                        }

                        // INTEGRAÇÃO: o arquivo precisa existir no sistema de arquivos
                        List<No> achados = new List<No>();
                        raiz.BuscarPorNome(partes[1], achados);

                        No arquivo = null;
                        foreach (No no in achados)
                        {
                            if (!no.EhPasta)   // só vale arquivo, pasta não imprime
                            {
                                arquivo = no;
                                break;
                            }
                        }

                        if (arquivo == null)
                        {
                            Erro($"O arquivo não existe no sistema de arquivos: {partes[1]}");
                            break;
                        }

                        Documento doc = spooler.Enviar(arquivo.Caminho(), paginas, prioridade);
                        Sucesso($"Documento #{doc.Id} enviado para a fila ({prioridade})");
                        logs.Adicionar("IMPRESSAO", $"Documento #{doc.Id} enviado: {doc.Arquivo} ({paginas} pag, {prioridade})");
                        break;
                    }

                // fila: mostra os documentos que estão esperando
                case "fila":
                    Write(spooler.MostrarFila());
                    break;

                // imprimir: imprime só o próximo da fila
                case "imprimir":
                    {
                        Documento doc = spooler.ImprimirProximo();
                        if (doc == null)
                        {
                            WriteLine("Fila vazia.");
                            break;
                        }
                        Sucesso($"Impresso: #{doc.Id} {doc.Arquivo} ({doc.Paginas} págs)");
                        logs.Adicionar("IMPRESSAO", $"Documento #{doc.Id} impresso: {doc.Arquivo}");
                        break;
                    }

                // imprimirtudo: imprime tudo até a fila esvaziar
                case "imprimirtudo":
                    {
                        Documento doc = spooler.ImprimirProximo();
                        if (doc == null)
                        {
                            WriteLine("Fila vazia.");
                            break;
                        }
                        while (doc != null)
                        {
                            Sucesso($"Impresso: #{doc.Id} {doc.Arquivo} ({doc.Paginas} págs)");
                            logs.Adicionar("IMPRESSAO", $"Documento #{doc.Id} impresso: {doc.Arquivo}");
                            doc = spooler.ImprimirProximo();
                        }
                        break;
                    }

                // relatorio: resumo final
                case "relatorio":
                    Write(spooler.Relatorio());
                    break;

                default:
                    Erro($"Comando não encontrado: {comando}");
                    break;
            }
        }
    }

    // ===== GERENCIADOR DE PROCESSOS =====
    // um mini terminal para criar e executar processos na CPU
    static void TerminalProcessos()
    {
        bool nosProcessos = true;

        LinhaDupla();
        WriteLine(" Gerenciador de Processos | digite 'ajuda' para ver os comandos");
        LinhaDupla();

        while (nosProcessos)
        {
            ForegroundColor = ConsoleColor.Yellow;
            Write("processos");
            ResetColor();
            Write(" > ");

            string entrada = ReadLine();
            if (string.IsNullOrWhiteSpace(entrada)) continue;

            string[] partes = entrada.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string comando = partes[0];

            switch (comando)
            {
                case "ajuda":
                    AjudaProcessos();
                    break;

                case "sair":
                    nosProcessos = false;
                    break;

                // criar <nome> <prioridade> <tempo>
                case "criar":
                    {
                        if (partes.Length < 4)
                        {
                            Erro("Uso: criar <nome> <prioridade> <tempo>");
                            break;
                        }

                        if (!int.TryParse(partes[2], out int prioridade))
                        {
                            Erro($"Prioridade inválida: {partes[2]}");
                            break;
                        }

                        if (!int.TryParse(partes[3], out int tempo) || tempo <= 0)
                        {
                            Erro($"Tempo inválido: {partes[3]}");
                            break;
                        }

                        Processo p = processos.Criar(partes[1], prioridade, tempo);
                        Sucesso($"Processo #{p.Id} criado ({p.Nome} | prioridade {p.Prioridade} | tempo {p.TempoExec})");
                        logs.Adicionar("PROCESSO", $"Processo #{p.Id} ({p.Nome}) criado com prioridade {p.Prioridade}");
                        break;
                    }

                // fila: exibe a fila de prontos
                case "fila":
                    Write(processos.MostrarFila());
                    break;

                // executar: executa o processo de maior prioridade
                case "executar":
                    {
                        Processo p = processos.ExecutarProximo(logs);
                        if (p == null)
                        {
                            WriteLine("Nenhum processo na fila.");
                            break;
                        }
                        Sucesso($"Processo #{p.Id} ({p.Nome}) concluído! Relógio atual: {processos.Relogio}");
                        break;
                    }

                // executartudo: executa toda a fila até esvaziar
                case "executartudo":
                    {
                        int qtd = processos.ExecutarTodos(logs);
                        if (qtd == 0)
                            WriteLine("Nenhum processo na fila.");
                        else
                            Sucesso($"{qtd} processo(s) finalizado(s)! Relógio atual: {processos.Relogio}");
                        break;
                    }

                // historico: mostra os processos já finalizados
                case "historico":
                    Write(processos.MostrarHistorico());
                    break;

                default:
                    Erro($"Comando não encontrado: {comando}");
                    break;
            }
        }
    }

    // ===== GERENCIADOR DE MEMÓRIA =====
    // um mini terminal para alocar, liberar e visualizar blocos da RAM
    static void TerminalMemoria()
    {
        bool naMemoria = true;

        LinhaDupla();
        WriteLine(" Gerenciador de Memória (First Fit) | digite 'ajuda' para ver os comandos");
        LinhaDupla();

        while (naMemoria)
        {
            ForegroundColor = ConsoleColor.Blue;
            Write("memoria");
            ResetColor();
            Write(" > ");

            string entrada = ReadLine();
            if (string.IsNullOrWhiteSpace(entrada)) continue;

            string[] partes = entrada.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string comando = partes[0];

            switch (comando)
            {
                case "ajuda":
                    AjudaMemoria();
                    break;

                case "sair":
                    naMemoria = false;
                    break;

                // malloc <tamanho>: aloca um bloco na RAM
                case "malloc":
                    {
                        if (partes.Length < 2)
                        {
                            Erro("Uso: malloc <tamanho>");
                            break;
                        }

                        if (!int.TryParse(partes[1], out int tamanho) || tamanho <= 0)
                        {
                            Erro($"Tamanho inválido: {partes[1]}");
                            break;
                        }

                        int id = memoria.Malloc(tamanho);
                        if (id == -1)
                        {
                            Erro($"Memória insuficiente para alocar {tamanho} unidades.");
                            logs.Adicionar("MEMORIA", $"Falha ao alocar {tamanho} unidades (memória insuficiente)");
                        }
                        else
                        {
                            Sucesso($"Bloco #{id} alocado ({tamanho} unidades)");
                            logs.Adicionar("MEMORIA", $"Bloco #{id} alocado com {tamanho} unidades");
                        }
                        break;
                    }

                // free <id>: libera o bloco ocupado pelo ID
                case "free":
                    {
                        if (partes.Length < 2)
                        {
                            Erro("Uso: free <id>");
                            break;
                        }

                        if (!int.TryParse(partes[1], out int id))
                        {
                            Erro($"ID inválido: {partes[1]}");
                            break;
                        }

                        if (memoria.Free(id))
                        {
                            Sucesso($"Bloco #{id} liberado.");
                            logs.Adicionar("MEMORIA", $"Bloco #{id} liberado da memória");
                        }
                        else
                        {
                            Erro($"Bloco #{id} não encontrado ou já está livre.");
                        }
                        break;
                    }

                // show: mostra o mapa visual da RAM
                case "show":
                    Write(memoria.Show());
                    break;

                default:
                    Erro($"Comando não encontrado: {comando}");
                    break;
            }
        }
    }

    // ===== MENU DE LOGS E RELATÓRIOS =====
    static void MenuLogsRelatorios()
    {
        LinhaDupla();
        WriteLine(" Logs e Relatórios do Gaia OS");
        LinhaDupla();
        WriteLine("  [1] Logs em ordem cronológica");
        WriteLine("  [2] Logs ordenados por tipo (Insertion Sort)");
        WriteLine("  [3] Histórico de processos finalizados");
        WriteLine("  [4] Relatório da fila de impressão");
        WriteLine("  [5] Estado atual da memória RAM");
        LinhaSimples();
        Write("Escolha: ");
        string escolha = ReadLine();

        LinhaSimples();
        switch (escolha)
        {
            case "1":
                Write(logs.Quantidade == 0 ? "(nenhum log)\n" : logs.Mostrar());
                break;
            case "2":
                Write(logs.Quantidade == 0 ? "(nenhum log)\n" : logs.MostrarOrdenadoPorTipo());
                break;
            case "3":
                Write(processos.MostrarHistorico());
                break;
            case "4":
                Write(spooler.Relatorio());
                break;
            case "5":
                Write(memoria.Show());
                break;
            default:
                Erro("Opção inválida.");
                break;
        }
        LinhaSimples();
    }

    // lista de comandos do gerenciador de memória
    static void AjudaMemoria()
    {
        LinhaSimples();
        WriteLine(" Comandos disponíveis:");
        WriteLine("  malloc <tamanho>   aloca bloco de memória (First Fit)");
        WriteLine("  free <id>          libera o bloco ocupado pelo ID");
        WriteLine("  show               exibe o estado visual da memória RAM");
        WriteLine("  sair               volta ao menu principal");
        LinhaSimples();
    }

    // lista de comandos do gerenciador de processos
    static void AjudaProcessos()
    {
        LinhaSimples();
        WriteLine(" Comandos disponíveis:");
        WriteLine("  criar <nome> <prioridade> <tempo>   cria um processo na fila de prontos");
        WriteLine("  fila                                mostra a fila ordenada por prioridade");
        WriteLine("  executar                            executa o processo de maior prioridade");
        WriteLine("  executartudo                        executa todos os processos da fila");
        WriteLine("  historico                           mostra os processos finalizados");
        WriteLine("  sair                                volta ao menu principal");
        LinhaSimples();
    }

    // lista de comandos do gerenciador de impressão
    static void AjudaImpressao()
    {
        LinhaSimples();
        WriteLine(" Comandos disponíveis:");
        WriteLine("  enviar <arquivo> <paginas> <prioridade>   prioridade: urgente, normal ou baixa");
        WriteLine("  fila                                      mostra os documentos esperando");
        WriteLine("  imprimir                                  imprime o próximo da fila");
        WriteLine("  imprimirtudo                              imprime até esvaziar a fila");
        WriteLine("  relatorio                                 ordem, tempo total e o que sobrou");
        WriteLine("  sair                                      volta ao menu principal");
        LinhaSimples();
    }

    // ===== PARTE VISUAL (decoração) =====

    // logo de abertura
    static void Banner()
    {
        ForegroundColor = ConsoleColor.Green;
        WriteLine("╔════════════════════════════════════════╗");
        WriteLine("║              GAIA OPERATING            ║");
        WriteLine("║                  SYSTEM                ║");
        WriteLine("╚════════════════════════════════════════╝");
        ResetColor();
    }

    // menu principal desenhado
    static void MostrarMenu()
    {
        ForegroundColor = ConsoleColor.Green;
        WriteLine("╔════════════════════════════════════════╗");
        WriteLine("║              MENU GAIA OS              ║");
        WriteLine("╚════════════════════════════════════════╝");
        ResetColor();
        WriteLine("  [1] Sistema de Arquivos");
        WriteLine("  [2] Salvar estado do sistema");
        WriteLine("  [3] Gerenciar impressão");
        WriteLine("  [4] Gerenciar processos");
        WriteLine("  [5] Gerenciar memória");
        WriteLine("  [6] Exibir logs e relatórios");
        WriteLine("  [0] Sair");
        LinhaSimples();
    }

    // lista de comandos do terminal
    static void Ajuda()
    {
        LinhaSimples();
        WriteLine(" Comandos disponíveis:");
        WriteLine("  pwd                      mostra o caminho atual");
        WriteLine("  ls                       lista o conteúdo da pasta");
        WriteLine("  cd <pasta>               entra na pasta (cd .. volta, cd / vai à raiz)");
        WriteLine("  mkdir <nome1> [nome2]... cria uma ou mais pastas");
        WriteLine("  touch <arq1> [arq2]...   cria um ou mais arquivos (ou touch <arq> <tam>)");
        WriteLine("  rm <nome1> [nome2]...    remove itens (ou rm * para limpar a pasta)");
        WriteLine("  tree                     mostra a árvore completa");
        WriteLine("  sair                     volta ao menu principal");
        WriteLine("  logs [tipo]              mostra o histórico (logs tipo = ordenado por tipo)");
        WriteLine("  find <nome>              busca por nome (a partir da pasta atual)");
        WriteLine("  find -e <extensao>       busca por extensão (ex: find -e pdf)");
        LinhaSimples();
    }

    // linha grossa decorativa
    static void LinhaDupla()
    {
        WriteLine("════════════════════════════════════════");
    }

    // linha fina decorativa
    static void LinhaSimples()
    {
        WriteLine("────────────────────────────────────────");
    }

    // mensagem de erro em vermelho
    static void Erro(string mensagem)
    {
        ForegroundColor = ConsoleColor.Red;
        WriteLine($"✖ {mensagem}");
        ResetColor();
    }

    // mensagem de sucesso em verde
    static void Sucesso(string mensagem)
    {
        ForegroundColor = ConsoleColor.Green;
        WriteLine($"✔ {mensagem}");
        ResetColor();
    }
}