using System.Collections;
using UnityEngine;

public class NaveSeleccionada : MonoBehaviour
{
    public GameObject[] prefabsNaves;
    public Transform puntoSpawnNave;
    public GameObject naveInstanciada;
    public int indiceNave;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        indiceNave = PlayerPrefs.GetInt("NaveSeleccionada", 0);
        if (indiceNave < 0 || indiceNave >= prefabsNaves.Length)
        {
            indiceNave = 0;
        }
        naveInstanciada = Instantiate(prefabsNaves[indiceNave], puntoSpawnNave.position, puntoSpawnNave.rotation, puntoSpawnNave);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
}
