using UnityEngine;

public class ataque
{
    private int forca;
    private string efeito;

    public ataque()
    {
        
    }

    public ataque(int forca)
    {
        this.forca = forca;
    }

    public ataque(string efeito)
    {
        this.efeito = efeito;
    }
    
    public string getEfeito()
    {
        return efeito;
    }

    public void setnome(string efeito)
    {
        this.efeito = efeito;
    }

    public int getForca()
    {
        return forca;
    }

    public void setForca(int forca)
    {
        this.forca = forca;
    }


}
