using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Botones : MonoBehaviour
{   
    public Select selectscript;
    public Misiones misionesscript;
    public GameObject canvaesc;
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
    public void CambiarDeEscena()
    {
        if (misionesscript.estadoActual != Misiones.EstadoMision.MisionActiva)
        {
            Debug.Log("No tenés ninguna misión activa.");
            return;
        }
        StartCoroutine(selectscript.TransicionDeEscena());
    }
    public void menuaincio()
    {
        SceneManager.LoadScene(1);
    }
    public void Continuar()
    {
        canvaesc.SetActive(false);
    }
    public void salir()
    {
        SceneManager.LoadScene(0);
    }
    
}
