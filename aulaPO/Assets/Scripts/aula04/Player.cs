using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Player 
{
    private string nome;
    private int vida;
    private List<Arma> armas = new List<Arma>();
    private Armadura armadura;
    private Escudo escudo;
    
    public Player(string nome, int vida)
    {
        this.nome = nome;
        this.vida = vida;
    }

    public void SetArma(Arma arma)
    {
        armas.Add(arma);
    } 
    
    public List<Arma> GetArmas()
    {
        return armas;
    }
    
    public void SetArmadura(Armadura armadura)
    {
        this.armadura = armadura;
    }

    public Armadura GetArmadura()
    {
        return armadura;
    }

    public void SetEscudo(Escudo escudo)
    {
        this.escudo = escudo;
    }

    public Escudo GetEscudo()
    {
        return escudo;
    }

    public void Atacar(Enemy enemy, Arma arma)
    {
       enemy.ReceiveDamage(arma.GetDano());
       Debug.Log($"{nome} atacou {enemy.GetName()} com {arma.GetNome()} causando {arma.GetDano()} de dano.");
    }

    public void ReceberDano(int dano)
    {
        int defesaTotal = armadura.GetResistencia() + escudo.GetDefesa();
        int danoFinal = dano - defesaTotal;
        int vida = danoFinal-defesaTotal;
        Debug.Log($"{nome} recebeu {dano} de dano após  defesa de {defesaTotal} recebeu apenas {danoFinal} de dano. Vida restante: {vida}");
        if (vida <= 0)
        {
            Debug.Log($"{nome} foi derrotado!");
        }
    }

    public void setNome(string nome)
    {
        this.nome = nome;
    }

    public string getNome()
    {
        return nome;
    }
}
