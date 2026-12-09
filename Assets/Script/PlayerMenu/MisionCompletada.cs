using UnityEngine;

public class MisionCompletada : MonoBehaviour
{
    public GameObject[] prefabmodelosdemisiones;
    public Transform puntoSpawn;
    public GameObject modelo;
    public int indicemodelo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        indicemodelo = PlayerPrefs.GetInt("misionseleccionada", 0);

        if (indicemodelo < 0 || indicemodelo >= prefabmodelosdemisiones.Length)
        {
            indicemodelo = 0;
        }
        modelo = Instantiate(prefabmodelosdemisiones[indicemodelo], puntoSpawn.position, puntoSpawn.rotation, puntoSpawn);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
