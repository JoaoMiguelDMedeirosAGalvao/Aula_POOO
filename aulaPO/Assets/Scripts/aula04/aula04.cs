using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class aula04 : MonoBehaviour
{
    void Start()
    {
        //ArrayLista();
        //Player player = new Player("Herói", 100);
        //Arma espada = new Arma("Espada", 25);
        //Enemy enemy = new Enemy("Bandido", 50, 100);
        //Armadura armadura = new Armadura("Armadura de pedra ancestral", 50);
        //Escudo escudo = new Escudo("Escudo de ferro", 30);
        //player.SetArma(espada);
        //player.SetArmadura(armadura);
        //player.SetEscudo(escudo);
        //player.Atacar(enemy, espada);   
        //enemy.Attack(player);
        //player.Atacar(enemy, espada);
        //enemy.Attack(player);
    }
    void ArrayLista()
    {
        //array
        int[] numeros = new int[3];
        numeros[0] = 10;
        numeros[1] = 20;
        numeros[2] = 30;
        Debug.Log("Primeiro posição: " + numeros[0]);
        for (int i = 0; i < numeros.Length; i++)
        {
            Debug.Log("Posição  " + (i +1) + " do array: " + numeros[i]);
        }
        foreach (int numero in numeros)
        {
            Debug.Log("Número do array: " + numero);
        }
        //lista
        List<string> frutas = new List<string>();
        frutas.Add("Maçã ('-')");
        frutas.Add("Banana ('o')");
        frutas.Add("Mixirica (S2_S2)");
        Debug.Log("Primeira fruta: " + frutas[0]);
        frutas.Remove("Banana ('o')");
        Debug.Log("Quantidade de frutas: " + frutas.Count);
        for (int i = 0; i < frutas.Count; i++)
        {
            Debug.Log("Fruta " + (i + 1) + ": " + frutas[i]);
        }   
        foreach (string fruta in frutas)
        {
            Debug.Log("Fruta: " + fruta);
        }
    }
}
