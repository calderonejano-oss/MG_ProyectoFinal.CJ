using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CambairDeEscena : MonoBehaviour
{
    public ContadorDEaros contadorDEaros;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")&&contadorDEaros.objetivoListo==true)
        {
            ParticleSystem vfx = other.GetComponentInChildren<ParticleSystem>();
            if (vfx != null)
            {
                StartCoroutine(ReproducirVFX(vfx));
            }
        }
    }
    public IEnumerator ReproducirVFX(ParticleSystem vfx)
    {
        vfx.Play();
        yield return new WaitForSeconds(1.5f);
        vfx.Stop();
        int indice = PlayerPrefs.GetInt("misionseleccionada", 0);

        if (indice == 0)
        {
            SceneManager.LoadScene(4);
        }
        else if (indice == 1)
        {
            SceneManager.LoadScene(3);
        }
        else if (indice == 2)
        {
            SceneManager.LoadScene(4);
        }
        else if (indice == 3)
        {
            SceneManager.LoadScene(3);
        }
       
    }
}
