<details>
<summary><strong>🇺🇸 Read in English</strong></summary>

# Gaia OS — Mini Operating System Simulation

A text-based Operating System simulation developed in **C# (.NET)** for the **Programming and Data Structures** course at **Universidade Estadual de Goiás (UEG) — Goianésia Campus**.

The project applies classic data structures implemented from scratch to manage CPU processes, print spooling, hierarchical file systems, tree searches, RAM allocation, disk persistence, and sorted event logging.

---

## Data Structures Used

| Module | Files | Structure / Algorithm | Description |
| :--- | :--- | :--- | :--- |
| **Process Manager** | `Processo.cs`, `GerenciadorProcessos.cs` | Linked Priority Queue | Non-preemptive scheduling ordered by highest priority, using FIFO tie-breaking by arrival order and a global clock. |
| **Print Spooler** | `Documento.cs`, `Spooler.cs` | Multiple FIFO Queues (`Queue<T>`) | Three independent queues (`urgente`, `normal`, `baixa`), integrated file validation against the file tree, and summary reporting. |
| **File System** | `No.cs` | N-ary Tree | Directories as internal nodes and files as leaf nodes, supporting full navigation and manipulation. |
| **File Search** | `No.cs` | Recursive Depth-First Search (DFS) | Recursive tree traversal by exact name (`find`) or file extension (`find -e`). |
| **Memory Manager** | `BlocoMemoria.cs`, `GerenciadorMemoria.cs` | Singly Linked List | Simulates 50 units of RAM using **First Fit** allocation (`malloc`), coalescing deallocation (`free`), and visual mapping (`show`). |
| **Disk Persistence** | `Disco.cs` | Plain-Text Serialization | Automatic saving and reconstruction of the file tree, metadata, and log history in `dados/arvore.txt` and `dados/logs.txt`. |
| **Logs & Sorting** | `Logs.cs`, `ListaLogs.cs` | Linked List + **Insertion Sort** | Chronological event logging with manual sorting by operation type via Insertion Sort. |

---

## How to Run

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download) installed (version 8.0 or higher).

### Steps
```bash
# Clone the repository
git clone [https://github.com/geanEterno/GAIA_OS.git](https://github.com/geanEterno/GAIA_OS.git)

# Navigate to the project directory
cd GAIA_OS/GaiaOS

# Run the application
dotnet run
```

---

## Features and Commands

### Main Menu
- `[1] Sistema de Arquivos` — Opens the directory and file manipulation shell.
- `[2] Salvar estado do sistema` — Manually saves the file tree and system logs to disk.
- `[3] Gerenciar impressão` — Opens the print spooler shell.
- `[4] Gerenciar processos` — Opens the CPU process scheduler shell.
- `[5] Gerenciar memória` — Opens the RAM allocation shell.
- `[6] Exibir logs e relatórios` — Displays chronological logs, type-sorted logs (Insertion Sort), finished process history, print spooler report, and current RAM state.
- `[0] Sair` — Checks for unsaved changes (prompting for confirmation if any exist) and exits the system.

### Module Commands

**1. File System (`[1]`)**
- `pwd` — Prints the current working directory path.
- `ls` — Lists directories and files in the current directory.
- `cd <folder>` — Changes directory (`cd ..` moves up one level, `cd /` returns to root).
- `mkdir <name1> [name2] ...` — Creates one or more directories at once.
- `touch <file1> [file2] ...` — Creates one or more files (or `touch <file> <size>` to set a custom size).
- `rm <name1> [name2] ...` — Removes one or more files/directories (or `rm *` to clear the current directory).
- `tree` — Displays the full directory tree starting from the current folder.
- `find <name>` — Searches for files or folders by name (DFS).
- `find -e <extension>` — Searches for files by extension (e.g., `find -e pdf`).
- `logs [tipo]` — Displays the event history (`logs tipo` sorts events by type via Insertion Sort).

**2. Print Spooler (`[3]`)**
- `enviar <file> <pages> <urgente|normal|baixa>` — Queues an existing file from the file system for printing.
- `fila` — Shows all documents waiting in each priority queue.
- `imprimir` — Prints the next document according to priority order.
- `imprimirtudo` — Processes the entire print queue until empty.
- `relatorio` — Displays print execution order, total time, count per priority, and pending jobs.

**3. Process Manager (`[4]`)**
- `criar <name> <priority> <time>` — Adds a new process to the ready queue.
- `fila` — Displays the ready queue ordered by priority.
- `executar` — Executes the highest-priority process to completion (non-preemptive).
- `executartudo` — Executes all queued processes sequentially.
- `historico` — Lists all completed processes.

**4. Memory Manager (`[5]`)**
- `malloc <size>` — Allocates a memory block in RAM using the **First Fit** strategy.
- `free <id>` — Frees the block matching the given ID and merges adjacent free blocks.
- `show` — Displays the visual RAM bar, used/free units, free fragments count, and linked list nodes.

---

## Project Structure

```text
GaiaOS/
├── BlocoMemoria.cs          # RAM linked list block node
├── Disco.cs                 # Disk persistence and reconstruction for tree and logs
├── Documento.cs             # Print queue document model
├── GerenciadorMemoria.cs    # First Fit allocation, coalescing free, and RAM visualization
├── GerenciadorProcessos.cs  # Priority queue and non-preemptive CPU scheduler
├── ListaLogs.cs             # Linked list of logs and Insertion Sort implementation
├── Logs.cs                  # Log entry node
├── No.cs                    # N-ary file system tree node and recursive DFS search
├── Processo.cs              # CPU process model
├── Program.cs               # Entry point, main menu, and interactive CLI shells
└── Spooler.cs               # Priority-based print queue manager
```

---

## Team

- **Gean Eterno Rodrigues** (and team) — Internet Systems (UEG — Goianésia)

</details>

---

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