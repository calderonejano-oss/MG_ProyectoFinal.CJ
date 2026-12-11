using UnityEngine;

public class RangoDeVision : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public EnemigosMov enemigosMov;
    public GameObject canvavida;
    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            enemigosMov.EntrarEnRango();
            canvavida.SetActive(true);
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            enemigosMov.SalirDeRango();
            canvavida.SetActive(false);
        }
    }
}
