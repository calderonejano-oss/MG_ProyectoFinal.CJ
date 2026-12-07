using System.Collections;
using UnityEngine;

public class corrutinafragmentos : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        activo = true;
        StartCoroutine(romperfrag());
    }
    public float tiempofrag;
    public GameObject gameObjectfrag;
    public bool activo;
    // Update is called once per frame
    void Update()
    {
        
    }
    public IEnumerator romperfrag()
    {   
        if(activo==true){ activo = false;yield return new WaitForSeconds(tiempofrag);
        Destroy(gameObjectfrag);}
       
    }
}
