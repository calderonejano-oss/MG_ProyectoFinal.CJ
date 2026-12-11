
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class Vida : MonoBehaviour
{
    
   void Start()
    {
        vidamaxima = vidaEnemigo;
    }
    public float vidaEnemigo;
    float vidamaxima;
    public float Gun1;
    public float Gun2;
    public float Gun3;
    public GameObject gameObjectprefab;
    public Image barradevida;
    public GameObject efectodeexplosion;
    // Update is called once per frame
    void Update()
    {
        if (barradevida)
        {
            barradevida.fillAmount = vidaEnemigo / vidamaxima;
        }
        if (vidaEnemigo <= 0)
        {
            
            Instantiate(efectodeexplosion,transform.position,quaternion.identity);
            Destroy(gameObjectprefab);
        }
       
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Gun1"))
        {
           vidaEnemigo -= Gun1;
           
        }
        if (collision.gameObject.CompareTag("Gun2"))
        {
           vidaEnemigo -= Gun2;
        }
        if (collision.gameObject.CompareTag("Gun3"))
        {
           vidaEnemigo -= Gun3;
        }
    }
}
