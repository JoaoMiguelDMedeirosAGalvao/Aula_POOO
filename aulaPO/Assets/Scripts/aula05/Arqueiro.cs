using UnityEngine;

public class Arqueiro : Personagem
{
    public Arqueiro(string nome, int vida, int flechas) : base(nome, vida, flechas)
    {
        
    }

    public override void ReceberDano(int dano)
    {
        vida -= dano;
        if(vida <= 0)
        {
            Debug.Log(nome + " foi derrotado!");
        }

    }
}
