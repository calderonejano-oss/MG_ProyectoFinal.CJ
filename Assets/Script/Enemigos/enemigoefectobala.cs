using Unity.Mathematics;
using UnityEngine;

public class enemigoefectobala : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public GameObject efectodeexplosion;
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {   
            GameObject  vfx = Instantiate(efectodeexplosion,transform.position,quaternion.identity);
            Destroy(vfx, 2f);
            Destroy(gameObject);
        }
    }
}
