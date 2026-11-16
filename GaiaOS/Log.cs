using System;

class Log
{
    public DateTime Hora;      // quando aconteceu
    public string Tipo;        // categoria, ex: "ARQUIVO"
    public string Mensagem;    // o que aconteceu
    public Log Proximo;        // aponta para o próximo log da lista

    public Log(string tipo, string mensagem)
    {
        Hora = DateTime.Now;
        Tipo = tipo;
        Mensagem = mensagem;
    }
}