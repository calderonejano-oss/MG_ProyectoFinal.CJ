using UnityEngine;

public class Botones : MonoBehaviour
{   
    public Select selectscript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Siguiente()
    {
        selectscript.SiguienteNave();
    }
    public void anterior()
    {
        selectscript.NaveAnterior();
    }
}
