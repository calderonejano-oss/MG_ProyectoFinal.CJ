using UnityEngine;

public class misionlaberinto : MonoBehaviour
{
    public Transform puntoSpawn;

    public GameObject modelodragon;
    public GameObject modelobuda;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int mision = PlayerPrefs.GetInt("MisionActual", 0);

        if (mision == 1)
        {
            modelodragon.transform.position = puntoSpawn.position;
        }
        else if (mision == 3)
        {
            modelobuda.transform.position = puntoSpawn.position;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
