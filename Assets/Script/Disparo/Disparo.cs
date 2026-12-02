using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Disparo : MonoBehaviour
{
    
    public GameObject[] prefabBala;
    public Transform[] puntosDisparo;
    public int indiceMunicion;
    public float ForceBala;
    public float tiempoDEvida;
    public bool puedeDisparar;
    public GameObject PlayerMenuPref;

    void Start()
    {
        string nombreEscena = SceneManager.GetActiveScene().name;

        if (nombreEscena.Contains("Menu"))
        {
            puedeDisparar = false;
        }
        if(nombreEscena.Contains("Espacio"))
        {
            puedeDisparar = true;
        }
        if (puntosDisparo.Length == 2)
        {
            indiceMunicion = 0;
        }
        else if (puntosDisparo.Length == 4)
        {
            indiceMunicion = 1;
        }
        else if (puntosDisparo.Length == 6)
        {
            indiceMunicion = 2;
        }
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && puedeDisparar == true)
        {
            for (int i = 0; i < puntosDisparo.Length; i++)
            {
                GameObject bala = Instantiate(prefabBala[indiceMunicion], puntosDisparo[i].position, puntosDisparo[i].rotation);
                bala.GetComponent<Rigidbody>().AddForce(puntosDisparo[i].forward * ForceBala, ForceMode.Impulse);
                Destroy(bala, tiempoDEvida);
            
            }
        }
    }
   
}
