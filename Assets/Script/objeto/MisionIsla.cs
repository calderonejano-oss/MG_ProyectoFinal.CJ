using UnityEngine;

public class MisionIsla : MonoBehaviour
{
    public Transform puntoSpawn;

    public GameObject modeloTaza;
    public GameObject modeloPersona;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int mision = PlayerPrefs.GetInt("MisionActual", 0);

        if (mision == 0)
        {
            modeloTaza.transform.position = puntoSpawn.position;
        }
        else if (mision == 2)
        {
            modeloPersona.transform.position = puntoSpawn.position;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
