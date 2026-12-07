using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fracture : MonoBehaviour
{
    [Tooltip("\"Fractured\" is the object that this will break into")]
    public GameObject fractured;
    public bool activo;
    public float fuerza;
    public float radio;
    public void Start()
    {
        activo = true;
    }
    public void FractureObject()
    {
        activo = false;
        GameObject roto = Instantiate(fractured, transform.position, transform.rotation);

        foreach (Rigidbody rb in roto.GetComponentsInChildren<Rigidbody>())
        {
            rb.useGravity = false;
            rb.AddExplosionForce(fuerza, transform.position, radio, 0f, ForceMode.Impulse);
        }
        
        Destroy(gameObject);
    }
    
}
