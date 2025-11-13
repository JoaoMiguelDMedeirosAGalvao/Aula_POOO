using UnityEngine;

public class magia
{
    private string nome;
    private int poder;
    private string descricao;
    private int contarMagias = 0;

    public magia(string nome, int poder, string descricao)
    {
        this.nome = nome;
        this.poder = poder;
        this.descricao = descricao;
        contarMagias++;
    }

    public magia()
    {
        contarMagias++;
    }

    public int getcontarMagias()
    {
        return contarMagias;
    }

    public string getnome()
    {
        return nome;
    }

    public void setnome(string nome)
    {
        this.nome = nome;
    }

    public int getpoder()
    {
        return poder;
    }

    public void setpoder(int poder)
    {
        this.poder = poder;
    }

    public string getdescricao()
    {
        return descricao;
    }

    public void setdescricao(string descricao)
    {
        this.descricao = descricao;
    }

    public string LancarMagia()
    {
        return "Lancando Magia: " + nome + " Com o poder a" + poder + "% de potencia" + " Descriçao:" + descricao;
    }

      public string LancarMagia(string alvo)
    {
        return "Lancando Magia: " + nome + " Com o poder a" + poder + "% de potencia no alvo " + alvo + " Descriçao:" + descricao;
    }
}
