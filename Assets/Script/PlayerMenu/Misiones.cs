using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class Misiones : MonoBehaviour
{
    public GameObject[] MisionesPrefabs;
    public Material[] MaterialesParticulas;
    public ParticleSystemRenderer particulasRenderer;
    public Transform SpawnPointMisones;
    [SerializeField]private int indice;
    public GameObject MisionEnEscena;
    [SerializeField]private float scala = 0.65f;
    [SerializeField]private float position = 2;
    [SerializeField]private float rotation = 180;

    public enum EstadoMision
    {
        SinMision,
        MisionActiva,
        MisionCompletada
    }
    public EstadoMision estadoActual = EstadoMision.SinMision;

    void Start()
    {
        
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
        PlayerPrefs.SetInt("misionseleccionada", indice);
        PlayerPrefs.Save();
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
        estadoActual = EstadoMision.MisionActiva;
    }
    IEnumerator CompletarMision()
    {
        estadoActual = EstadoMision.MisionCompletada;
        yield return new WaitForSeconds(2f);
        Destroy(MisionEnEscena);
        estadoActual = EstadoMision.SinMision;
    }
}
