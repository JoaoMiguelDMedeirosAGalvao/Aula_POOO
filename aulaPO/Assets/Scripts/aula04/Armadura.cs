using UnityEngine;

public class Armadura
{
    private string nome;
    private int resistencia;

    public Armadura(string nome, int resistencia)
    {
        this.nome = nome;
        this.resistencia = resistencia;
    }

    public int GetResistencia()
    {
        return resistencia;
    }

    public string GetNome()
    {
        return nome;
    }
}
