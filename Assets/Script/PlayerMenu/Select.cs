using UnityEngine;

public class Select : MonoBehaviour
{
    public GameObject[] prefabNaves;
    public Transform puntoDeExhibicion;
    public int indice;
    [SerializeField]private GameObject contenedorEnEscena;

    void Start()
    {
        MostrarNave();
    }
    public void MostrarNave()
    {
        Destroy(contenedorEnEscena);
        contenedorEnEscena = Instantiate(prefabNaves[indice], puntoDeExhibicion.position, puntoDeExhibicion.rotation);
    }

    public void SiguienteNave()
    {
        indice++;
        if (indice >= prefabNaves.Length) indice = 0;
        MostrarNave();
    }

    public void NaveAnterior()
    {
        indice--;
        if (indice < 0) indice = prefabNaves.Length - 1;
        MostrarNave();
    }
}
