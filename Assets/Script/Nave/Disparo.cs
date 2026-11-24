using System;
using UnityEngine;

public class Disparo : MonoBehaviour
{
    [SerializeField] private Transform[] SpawnBalas;
    [SerializeField] private GameObject[] prefabs;
    [SerializeField] private float bulletForce;
    public Rigidbody rb;
    
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            GameObject balaLeft = Instantiate(prefabs[0], SpawnBalas[0].position, SpawnBalas[0].rotation);
            balaLeft.GetComponent<Rigidbody>().AddForce(SpawnBalas[0].forward * bulletForce, ForceMode.Impulse);
            GameObject balaRight = Instantiate(prefabs[1], SpawnBalas[1].position, SpawnBalas[1].rotation);
            balaRight.GetComponent<Rigidbody>().AddForce(SpawnBalas[1].forward * bulletForce, ForceMode.Impulse);
        }
        
    }
   
}
