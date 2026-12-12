using UnityEngine;

public class Botonesislas : MonoBehaviour
{
    public GameObject canvareclamar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Salirdelcanva()
    {
        Time.timeScale = 1f;
        canvareclamar.SetActive(false);
       Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
