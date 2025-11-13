using UnityEngine;
using UnityEngine.UIElements;

public class aula03 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        magia m = new magia("enterrar na areia ", 50, " nao era atolar? ");

        magia gelo = new magia();
        gelo.setnome("raio de gelo ");
        gelo.setpoder(40);
        gelo.setdescricao("Raio congelante ");
        Debug.Log(m.LancarMagia());
        Debug.Log(gelo.LancarMagia("Troll "));
        Debug.Log("Total de Magias Criadas:  " + m.getcontarMagias());
        float tempo = Time.deltaTime;
        Application.targetFrameRate = 60;

        //1º parte
        inimigo Goblin = new inimigo(100, "Goblin");
        Debug.Log("Inimigo se aproxima: " + Goblin.getName() + " ele tem a vida em " + Goblin.getHealth());

        //2º parte
        inimigo goblin = new inimigo(" goblin ");
        Debug.Log(" Inimigo aparece " + goblin.getName());

        inimigo Q = new inimigo(100);
        Debug.Log("Inimigo misterioso aparece com " + Q.getHealth() + " de vida");

        //3º parte
        ataque a = new ataque(100);
        Debug.Log("Ataque com forca: " + a.getForca());
        ataque b = new ataque("veneno");
        Debug.Log("Ataque com efeito de " + b.getEfeito());
        ataque c = new ataque();
        Debug.Log("Ataque simples");


        //4º parte
        inimigo d = new inimigo();
        Debug.Log("Total de inimgos que voce enfrentou:  " + d.getcontarInimigos());
    }

    // Update is called once per frame

    void Update()
    {
        
    }
}
