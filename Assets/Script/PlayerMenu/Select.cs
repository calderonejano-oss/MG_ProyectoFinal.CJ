using UnityEngine;

public class Select : MonoBehaviour
{
    public GameObject prefabNaves;
    public Transform puntoDeExhibicion;
    public int indice;
    private GameObject contenedorEnEscena;

    public void MostrarNave()
    {
        int totalNaves = contenedorEnEscena.transform.childCount;

        for (int i = 0; i < totalNaves; i++)
        {
            prefabNaves  = contenedorEnEscena.transform.GetChild(i).gameObject;
            prefabNaves.SetActive(i == indice);
        }
    }

    void Start()
    {
        contenedorEnEscena = Instantiate(prefabNaves, puntoDeExhibicion);
        MostrarNave();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
