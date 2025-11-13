using UnityEditor;
using UnityEngine;

public abstract class Personagem
{
    //private TipoPersonagem tipo;
    protected string nome;
    protected int vida;
    protected int flechas;

    public Personagem(string nome, int vida, int flechas) 
    {
        this.nome = nome;
        if(vida > 100)
        {
            this.vida = 100;
        }
        this.vida = vida;
        this.flechas = flechas;
    }

 
    public string GetNome()
    {
        return nome;
    }
    public void SetNome(string nome)
    {
        this.nome = nome;
    }
    public int GetVida()
    {
        return vida;
    }
    public void SetVida(int vida)
    {
        this.vida = vida;
    }

    public int GetFlechas()
    {
        return flechas;
    }

    public void SetFlechas(int flechas)
    {
        this.flechas = flechas;
    }   
    public void Atirarflecha()
    {
        flechas -= 1;
        if(flechas == 0)
        {
            Debug.Log("Sem flechas");
        }
    }
    public abstract void ReceberDano(int dano);
}
