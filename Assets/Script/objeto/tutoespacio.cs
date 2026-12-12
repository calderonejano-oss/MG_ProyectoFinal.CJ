using UnityEngine;

public class tutoespacio : MonoBehaviour
{
    public GameObject canvatuto;
    public GameObject UI;
    public Disparo disparo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        disparo = FindFirstObjectByType<Disparo>();
        UI.SetActive(false);
        canvatuto.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        disparo.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void CerrarTutorial()
    {
        UI.SetActive(true);
        canvatuto.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        disparo.enabled = true;
    }
}
