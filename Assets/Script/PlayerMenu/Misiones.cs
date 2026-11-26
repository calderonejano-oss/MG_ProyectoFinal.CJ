using Unity.Mathematics;
using UnityEngine;

public class Misiones : MonoBehaviour
{
    public GameObject[] MisionesPrefabs;
    public Material[] MaterialesParticulas;
    public ParticleSystemRenderer particulasRenderer;
    public Transform SpawnPointMisones;
    public int indice;
    public GameObject MisionEnEscena;
    public float scala = 0.65f;
    public float position = 2;
    public float rotation = 180;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MostrarMision();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void MostrarMision()
    {
        Destroy(MisionEnEscena);
        indice = UnityEngine.Random.Range(0, MisionesPrefabs.Length);
        MisionEnEscena = Instantiate(MisionesPrefabs[indice], SpawnPointMisones.position, SpawnPointMisones.rotation);
        particulasRenderer.material = MaterialesParticulas[indice];
        if(indice == 1)
        {
            MisionEnEscena.transform.rotation = Quaternion.Euler(0,0,rotation);
        }
        if (indice == 0)
        {
            MisionEnEscena.transform.position = new Vector3(SpawnPointMisones.position.x,position,SpawnPointMisones.position.z);
            MisionEnEscena.transform.localScale = new Vector3(scala,scala,scala);
        }
        if (indice == 3)
        {
            MisionEnEscena.transform.rotation = Quaternion.Euler(0,90,0);
            MisionEnEscena.transform.localScale = new Vector3(scala,scala,scala);
            MisionEnEscena.transform.position = new Vector3(SpawnPointMisones.position.x,2.2f,SpawnPointMisones.position.z);
        }
    }
}
