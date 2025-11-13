using UnityEngine;

public class Aula05 : MonoBehaviour
{
    void Start()
    {
        Arqueiro arq = new Arqueiro("Legolas", 100, 2);


        arq.Atirarflecha();
        Debug.Log("Flechas restantes: " + arq.GetFlechas());
        arq.Atirarflecha();
    }
   

}
