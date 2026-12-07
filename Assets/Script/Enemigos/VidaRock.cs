using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class VidaRock : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public float vida;
    public float Gun1;
    public float Gun2;
    public float Gun3;
    public GameObject gameObjectprefab;
    public GameObject efectodeexplosion;
    public Fracture fracture;
    // Update is called once per frame
    void Update()
    {
        if (vida <= 0)
        {
            
            Instantiate(efectodeexplosion,transform.position,quaternion.identity);
            fracture.FractureObject();
            Destroy(gameObjectprefab);
        }
       
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Gun1"))
        {
           vida -= Gun1;
        }
        if (collision.gameObject.CompareTag("Gun2"))
        {
           vida -= Gun2;
        }
        if (collision.gameObject.CompareTag("Gun3"))
        {
           vida -= Gun3;
        }
    }

}
