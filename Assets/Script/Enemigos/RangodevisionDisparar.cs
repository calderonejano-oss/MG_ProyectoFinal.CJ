using UnityEngine;

public class RangodevisionDisparar : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public EnemigoDisparo enemigoDisparo;
    public bool puededisparar;
    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            puededisparar = true;
            StartCoroutine(enemigoDisparo.disparo());
            
        } 
       
    }
    public void OnTriggerExit(Collider other)
    {
       if (other.CompareTag("Player"))
        {
            puededisparar = false;
            
        } 
    }
}
