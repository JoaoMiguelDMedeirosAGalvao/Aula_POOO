using UnityEngine;

public class Paladino : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Paladino paladino = new Paladino();
        Revolver revolver = new Revolver("Revolver do paladino", 40);
       
        revolver.Atirar();
        revolver.Usar();
        
        Espada espada = new Espada("Espada do paladino", 30);
        espada.Cortar();
        espada.Usar();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
