using UnityEngine;

public class CamaraSelectShip : MonoBehaviour
{
    public GameObject camaraSelectShip;
    public bool camaraActivada;
    public CamaraFirtPerson camaraFirtPerson;
    void Start()
    {
        
    }
    void Awake()
    {
        camaraSelectShip.SetActive(false);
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
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")&& camaraActivada == true)
        {
            camaraSelectShip.SetActive(false);
            camaraActivada = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            
        }
    }
}
