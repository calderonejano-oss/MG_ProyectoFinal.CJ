using UnityEngine;

public class CamaraSelectShip : MonoBehaviour
{
    public GameObject camaraSelectShip;
    public bool camaraActivada;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            camaraSelectShip.SetActive(true);
            camaraActivada = true;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")&& camaraActivada == true)
        {
            camaraSelectShip.SetActive(false);
            camaraActivada = false;
        }
    }
}
