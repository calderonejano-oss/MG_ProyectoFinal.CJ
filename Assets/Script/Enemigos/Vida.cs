using Unity.Mathematics;
using UnityEngine;

public class Vida : MonoBehaviour
{
    
   void Start()
    {
        
    }
    public float vidaEnemigo;
    public float Gun1;
    public float Gun2;
    public float Gun3;
    public GameObject gameObjectprefab;
    public GameObject efectodeexplosion;
    // Update is called once per frame
    void Update()
    {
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
