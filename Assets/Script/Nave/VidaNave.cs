using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class VidaNave : MonoBehaviour
{
    private float vidaMaxima;
    public float vidaNave;
    public float gunEnemigo;
    public float choqueenemigo;
    public GameObject naveinstanciada;
    public Image barradevida;
    public GameObject efectodeexplosion;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        vidaMaxima = vidaNave;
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
           morir();
        }
    }
    public void morir()
    {
        if (vidaNave <= 0)
        {
            Debug.Log("muerto");
            Instantiate(efectodeexplosion,transform.position,quaternion.identity);
            Destroy(naveinstanciada);
        }
    }
}
