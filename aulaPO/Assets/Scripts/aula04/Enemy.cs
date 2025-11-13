using UnityEngine;
using UnityEngine.Video;

public class Enemy
{
    private string name;
    private int health;
    private int damage;

    public Enemy(string name, int health, int damage)
    {
        this.name = name;
        this.health = health;
        this.damage = damage;
    }

    public void Attack(Player player)
    {
        player.ReceberDano(damage);
        Debug.Log($"{name} atacou {player.getNome()} causando {damage} de dano.");
    }

    public void ReceiveDamage(int damage)
    {
        health -= damage;
        Debug.Log($"{name} recebeu {damage} de dano. Vida restante: {health}");
        if (health <= 0)
        {
            Debug.Log($"{name} foi derrotado!");
        }
    }

    public string GetName()
    {
        return name;
    }
}
