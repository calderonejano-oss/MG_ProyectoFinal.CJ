using System.Collections;
using UnityEngine;

public class EnemigoDisparo : MonoBehaviour
{
    public GameObject balaEnemigaPrefab;
    public Transform[] puntoDisparo;
    public float speed;
    public float tiempoEntreDisparos;
    public RangodevisionDisparar rangodevisionDisparar;
    public float tiempoDEvida = 3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator disparo()
    {
        while(rangodevisionDisparar.puededisparar == true)
        {
            for (int i = 0; i < puntoDisparo.Length; i++)
            {
                GameObject bala = Instantiate(balaEnemigaPrefab, puntoDisparo[i].position, puntoDisparo[i].rotation);
                bala.GetComponent<Rigidbody>().AddForce(puntoDisparo[i].forward * speed,ForceMode.Impulse); 
                Destroy(bala, tiempoDEvida);                
            }
            yield return new WaitForSeconds(tiempoEntreDisparos);
           
        }
       
    }
}
