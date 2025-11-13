using UnityEngine;

public class Escudo
{

    private string nome;
    private int defesa;
    public Escudo(string nome, int defesa)
    {
        this.nome = nome;
        this.defesa = defesa;
    }

    public int GetDefesa()
    {
        return defesa;
    }

    public string GetNome()
    {
        return nome;
    }
}
