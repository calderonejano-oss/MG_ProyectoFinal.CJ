using UnityEngine;
using UnityEngine.UI;

public class InteractiveUI : MonoBehaviour
{
    public GameObject canvasMisiones;
    public bool Eactiva;
    public Misiones misiones;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvasMisiones.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        ActivarMision();
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && misiones.estadoActual != Misiones.EstadoMision.MisionActiva)
        {
            canvasMisiones.SetActive(true);
            Eactiva = true;
        }
        else if (other.CompareTag("Player"))
        {
            canvasMisiones.SetActive(false);
            Eactiva = false;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player") && Eactiva == true)
        {
            canvasMisiones.SetActive(false);
            Eactiva = false;
        }
    }
    public void ActivarMision()
    {
        if (Eactiva == true && Input.GetKeyDown(KeyCode.E)&& misiones.estadoActual == Misiones.EstadoMision.SinMision)
        {
            misiones.MostrarMision();
            canvasMisiones.SetActive(false);
        }
    }
}
