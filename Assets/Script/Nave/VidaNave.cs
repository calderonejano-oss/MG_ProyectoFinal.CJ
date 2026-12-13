using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class VidaNave : MonoBehaviour
{
    private float vidaMaxima;
    public float vidaNave;
    public float gunEnemigo;
    public float choqueenemigo;
    public GameObject naveinstanciada;
    public Image barradevida;
    public GameObject efectodeexplosion;
    public GameObject canvamuerte;
     public GameObject canvamuerte2;
    public Image imagenmuerte;
     public Image imagenmuerte2;
    public float SpeedImagenTransicion;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        vidaMaxima = vidaNave;
        canvamuerte.SetActive(false);
        canvamuerte2.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
        if (barradevida)
        {
            barradevida.fillAmount = vidaNave / vidaMaxima;
        }
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("gunEnemigo"))
        {
           vidaNave -= gunEnemigo;
           Debug.Log("golpeado");
            if(vidaNave <= 0)
            {
                StartCoroutine(morir());
            }
           
        }
    }
    public IEnumerator morir()
    {
        Debug.Log("muerto");
        Instantiate(efectodeexplosion,transform.position,Quaternion.identity);
        if (naveinstanciada != null)
        {
            foreach (Renderer r in naveinstanciada.GetComponentsInChildren<Renderer>())
            {
                r.enabled = false;
            }
        }
        StartCoroutine(TransicionDeEscena());
        yield return new WaitForSecondsRealtime(2);
        StartCoroutine(hasmuerto());
        yield return new WaitForSecondsRealtime(2);
        StartCoroutine(hasmuertoExit());
        yield return new WaitForSecondsRealtime(2f);
        SceneManager.LoadScene(0);  
         canvamuerte.SetActive(false);
        canvamuerte2.SetActive(false);
    }
    public IEnumerator TransicionDeEscena()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        canvamuerte.SetActive(true);
        Color c = imagenmuerte.color;
        float alpha = c.a;
        while (alpha < 1f)
        {
            alpha += Time.deltaTime * SpeedImagenTransicion;
            c.a = Mathf.Clamp01(alpha);
            imagenmuerte.color = c;
            yield return null;
        }
  
    }
    public IEnumerator hasmuerto()
    {
        canvamuerte2.SetActive(true);
        imagenmuerte2.transform.localScale = Vector3.zero;
        float escala = 0f;
        while (escala < 1f)
        {
            escala += Time.deltaTime * SpeedImagenTransicion;
            float s = Mathf.Clamp01(escala);
            imagenmuerte2.transform.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
    }
    public IEnumerator hasmuertoExit()
    {
        canvamuerte2.SetActive(true);
       imagenmuerte2.transform.localScale = Vector3.one;
        float escala = 1f;
        while (escala > 0f)
        {
            escala -= Time.deltaTime * SpeedImagenTransicion;
            float s = Mathf.Clamp01(escala);
            imagenmuerte2.transform.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
    }
}
