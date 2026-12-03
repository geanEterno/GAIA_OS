[🇺🇸 Read in English](README.en.md)

# Gaia OS — Simulação de Mini Sistema Operacional

Simulação em modo texto de um Sistema Operacional desenvolvida em **C# (.NET)** para a disciplina de **Programação e Estruturas de Dados** da **Universidade Estadual de Goiás (UEG) — Unidade Universitária de Goianésia**.

O projeto aplica estruturas de dados clássicas implementadas na prática para gerenciar processos, fila de impressão, sistema de arquivos hierárquico, buscas em árvore, alocação de memória RAM, persistência em disco e registro ordenado de logs.

---

## Estruturas de Dados Utilizadas

| Módulo | Arquivos | Estrutura / Algoritmo | Descrição |
| :--- | :--- | :--- | :--- |
| **Gerenciador de Processos** | `Processo.cs`, `GerenciadorProcessos.cs` | Fila de Prioridade Encadeada | Escalonamento não preemptivo ordenado pela maior prioridade, com desempate por ordem de chegada (FIFO) e avanço de relógio. |
| **Spooler de Impressão** | `Documento.cs`, `Spooler.cs` | Múltiplas Filas (`Queue<T>` FIFO) | Três filas independentes (`urgente`, `normal`, `baixa`), validação integrada com o sistema de arquivos e relatório final. |
| **Sistema de Arquivos** | `No.cs` | Árvore N-ária | Diretórios como nós internos e arquivos como nós folha, suportando navegação e manipulação completa. |
| **Busca de Arquivos** | `No.cs` | Busca em Profundidade (DFS Recursiva) | Percurso recursivo na árvore por nome exato (`find`) ou por extensão (`find -e`). |
| **Gerenciador de Memória** | `BlocoMemoria.cs`, `GerenciadorMemoria.cs` | Lista Encadeada | Simulação de 50 unidades de RAM com alocação **First Fit** (`malloc`), liberação com coalescência (`free`) e mapa visual (`show`). |
| **Persistência em Disco** | `Disco.cs` | Serialização em Arquivos de Texto | Gravação e reconstrução automática da árvore de arquivos, metadados e histórico de logs em `dados/arvore.txt` e `dados/logs.txt`. |
| **Logs e Ordenação** | `Logs.cs`, `ListaLogs.cs` | Lista Encadeada + **Insertion Sort** | Registro cronológico de eventos com ordenação manual por tipo de operação via Insertion Sort. |

---

## Como Executar

### Pré-requisitos
- [.NET SDK](https://dotnet.microsoft.com/download) instalado (versão 8.0 ou superior).

### Passos
```bash
# Clonar o repositório
git clone [https://github.com/geanEterno/GAIA_OS.git](https://github.com/geanEterno/GAIA_OS.git)

# Acessar a pasta do projeto
cd GAIA_OS/GaiaOS

# Executar o sistema
dotnet run
```

---

## Funcionalidades e Comandos

### Menu Principal
- `[1] Sistema de Arquivos` — Abre o terminal de manipulação de pastas e arquivos.
- `[2] Salvar estado do sistema` — Grava manualmente a árvore e os logs em disco.
- `[3] Gerenciar impressão` — Abre o terminal do spooler de impressão.
- `[4] Gerenciar processos` — Abre o terminal do escalonador de CPU.
- `[5] Gerenciar memória` — Abre o terminal de alocação de memória RAM.
- `[6] Exibir logs e relatórios` — Exibe logs cronológicos, logs ordenados por tipo (Insertion Sort), histórico de processos, relatório de impressão e estado da RAM.
- `[0] Sair` — Verifica se há alterações não salvas (solicitando confirmação caso existam) e encerra o sistema.

### Comandos por Módulo

**1. Sistema de Arquivos (`[1]`)**
- `pwd` — Exibe o caminho completo do diretório atual.
- `ls` — Lista pastas e arquivos do diretório atual.
- `cd <pasta>` — Entra em uma subpasta (`cd ..` sobe um nível, `cd /` retorna à raiz).
- `mkdir <nome1> [nome2] ...` — Cria um ou mais diretórios de uma só vez.
- `touch <arq1> [arq2] ...` — Cria um ou mais arquivos (ou `touch <arq> <tamanho>` para definir o tamanho de um arquivo).
- `rm <nome1> [nome2] ...` — Remove um ou mais arquivos/diretórios (ou `rm *` para limpar todo o diretório atual).
- `tree` — Exibe a estrutura completa em árvore a partir do diretório atual.
- `find <nome>` — Busca arquivos ou pastas pelo nome (DFS).
- `find -e <extensao>` — Busca arquivos pela extensão (ex: `find -e pdf`).
- `logs [tipo]` — Exibe o histórico de eventos (`logs tipo` ordena via Insertion Sort).

**2. Gerenciador de Impressão (`[3]`)**
- `enviar <arquivo> <paginas> <urgente|normal|baixa>` — Envia um arquivo existente na árvore para a fila de impressão.
- `fila` — Mostra os documentos aguardando impressão em cada prioridade.
- `imprimir` — Imprime o próximo documento seguindo a prioridade.
- `imprimirtudo` — Processa toda a fila de impressão até esvaziar.
- `relatorio` — Exibe a ordem de impressão, tempo total, contagem por prioridade e documentos pendentes.

**3. Gerenciador de Processos (`[4]`)**
- `criar <nome> <prioridade> <tempo>` — Adiciona um processo à fila de prontos.
- `fila` — Exibe a fila ordenada por prioridade.
- `executar` — Executa o processo de maior prioridade até o fim (não preemptivo).
- `executartudo` — Executa todos os processos da fila sequencialmente.
- `historico` — Lista todos os processos já finalizados.

**4. Gerenciador de Memória (`[5]`)**
- `malloc <tamanho>` — Aloca um bloco na RAM utilizando a estratégia **First Fit**.
- `free <id>` — Libera o bloco ocupado pelo identificador e une blocos livres adjacentes.
- `show` — Exibe a barra visual da RAM, total usado, livre, fragmentos livres e os nós da lista encadeada.

---

## Estrutura do Projeto

```text
GaiaOS/
├── BlocoMemoria.cs          # Nó da lista encadeada da memória RAM
├── Disco.cs                 # Persistência e reconstrução da árvore e logs em disco
├── Documento.cs             # Modelo de documento da fila de impressão
├── GerenciadorMemoria.cs    # Alocação First Fit, liberação e visualização da RAM
├── GerenciadorProcessos.cs  # Fila de prioridade e escalonamento não preemptivo
├── ListaLogs.cs             # Lista encadeada de logs e ordenação Insertion Sort
├── Logs.cs                  # Nó de registro de log
├── No.cs                    # Nó da árvore do sistema de arquivos e buscas DFS
├── Processo.cs              # Modelo de processo da CPU
├── Program.cs               # Ponto de entrada, menus e terminais interativos
└── Spooler.cs               # Gerenciador das filas de impressão por prioridade
```

---

## Equipe

- **Gean Eterno Rodrigues** (e equipe) — Sistemas para Internet (UEG — Goianésia)