using UnityEngine;

public class Select : MonoBehaviour
{
    public GameObject[] prefabNaves;
    public Transform puntoDeExhibicion;
    public int indice;
    [SerializeField]private GameObject contenedorEnEscena;
    public float velocidadGiro;
    public GameObject Bloqueado;
    public GameObject Juagar;
    public bool EstaBloqueado;

    void Start()
    {
        MostrarNave();
    }
    public void MostrarNave()
    {
        Destroy(contenedorEnEscena);
        contenedorEnEscena = Instantiate(prefabNaves[indice], puntoDeExhibicion.position, puntoDeExhibicion.rotation);
        if(indice >= 3)
        {
            Bloqueado.SetActive(true);
            EstaBloqueado = true;
            Juagar.SetActive(false);
        }
        else if (indice <= 2){Bloqueado.SetActive(false);EstaBloqueado=false;Juagar.SetActive(true);}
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
    void Update()
    {
        contenedorEnEscena.transform.Rotate(0f, velocidadGiro * Time.deltaTime, 0f, Space.World);
    }

}
