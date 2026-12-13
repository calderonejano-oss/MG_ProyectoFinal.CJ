using UnityEngine;

public class MisionIsla : MonoBehaviour
{
    public Transform puntoSpawn;

    public GameObject modeloTaza;
    public GameObject modeloPersona;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int misiones = PlayerPrefs.GetInt("misionseleccionada", 0);
        Debug.Log("MisionActual en laberinto: " + misiones);
        if (misiones == 2)
        {
            modeloTaza.transform.position = puntoSpawn.position;
        }
        else if (misiones == 0)
        {
            modeloPersona.transform.position = puntoSpawn.position;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
