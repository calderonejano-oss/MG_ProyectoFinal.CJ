using System.Collections;
using UnityEngine;

public class SpawnEnemigo : MonoBehaviour
{
    public GameObject[] enemigosPrefab;
    public Transform[] spawn;
    public int cantidadInicial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cantidadInicial = Random.Range(10,30);
        for (int i = 0; i < cantidadInicial; i++)
        {
            SpawnearUno();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SpawnearUno()
    {
        int indiceEnemigo = Random.Range(0, enemigosPrefab.Length);
        int indicePunto = Random.Range(0, spawn.Length);
        Transform punto = spawn[indicePunto];
        Instantiate(enemigosPrefab[indiceEnemigo], punto.position, punto.rotation);
    }
}
