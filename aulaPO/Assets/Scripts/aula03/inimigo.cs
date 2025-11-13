using UnityEngine;

public class inimigo
{
    private string name;
    private int health;
    private int contarInimigos = 0;

    public inimigo(int health, string name)
    {
        this.name = name;
        this.health = health;
        contarInimigos++;
    }

    public inimigo()
    {
        contarInimigos++;
    }

    public int getcontarInimigos()
    {
        return contarInimigos;
    }

    public inimigo(int health)
    {
        this.health = 100;
        contarInimigos++;
    }

    public inimigo(string name)
    {
        this.name = name;
        contarInimigos++;
    }

    public int getHealth()
    {
        return health;
    }

    public string getName()
    {
        return name;
    }

    public void setName(string name)
    {
        this.name = name;
    }

    public void setHealth(int health)
    {
        this.health = health;
    }
}
