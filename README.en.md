[🇧🇷 Ler em Português](README.md)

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