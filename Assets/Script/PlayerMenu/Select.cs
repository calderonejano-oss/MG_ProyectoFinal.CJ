using System.Collections;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Select : MonoBehaviour
{
    public GameObject[] prefabNaves;
    public Transform puntoDeExhibicion;
    [SerializeField]private int indice;
    [SerializeField]private GameObject contenedorEnEscena;
    [SerializeField]private float velocidadGiro;
    public GameObject Bloqueado;
    public GameObject Juagar;
    public bool EstaBloqueado;


    public GameObject canvasTransicion;
    public Image ImagenCambiarEscena;
    [SerializeField]private float SpeedImagenTransicion;
    [Range(0f, 3f)]
    [SerializeField]private float tiempo;
    void Awake()
    {
        canvasTransicion.SetActive(false);
        Color c = ImagenCambiarEscena.color;
        c.a = 0f;
        ImagenCambiarEscena.color = c;
    }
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
    public IEnumerator TransicionDeEscena()
    {
        Cursor.lockState = CursorLockMode.Locked;
        canvasTransicion.SetActive(true);
        Color c = ImagenCambiarEscena.color;
        float alpha = c.a;
        PlayerPrefs.SetInt("NaveSeleccionada", indice);
        PlayerPrefs.Save();
        while (alpha < 1f)
        {
            alpha += Time.deltaTime * SpeedImagenTransicion;
            c.a = Mathf.Clamp01(alpha);
            ImagenCambiarEscena.color = c;
            yield return null;
        }
        yield return new WaitForSeconds(tiempo);
        SceneManager.LoadScene(2);
  
    }

}
