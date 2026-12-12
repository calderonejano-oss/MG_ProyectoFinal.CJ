using UnityEngine;

public class MisionRecolectar : MonoBehaviour
{
    public GameObject prefabmodelo;
    public GameObject canvareclamar;
    public VolverMenu volverMenu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvareclamar.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            prefabmodelo.SetActive(false);
            canvareclamar.SetActive(true);
            Time.timeScale = 0f;
            volverMenu.activado=true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
   
}
