using System;

// Um documento enviado para a impressora
class Documento
{
    public int Id;             // identificador do documento
    public string Arquivo;     // caminho do arquivo no Gaia OS (ex: /docs/cv.pdf)
    public int Paginas;        // quantas páginas tem
    public string Prioridade;  // "urgente", "normal" ou "baixa"
    public int Chegada;        // ordem de chegada (0, 1, 2...)

    public Documento(int id, string arquivo, int paginas, string prioridade, int chegada)
    {
        Id = id;
        Arquivo = arquivo;
        Paginas = paginas;
        Prioridade = prioridade;
        Chegada = chegada;
    }
}