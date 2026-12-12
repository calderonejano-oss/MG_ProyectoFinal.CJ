using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VolverMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        activado = false;
    }
    public bool activado;
    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && activado == true)
        {
            PlayerPrefs.SetInt("pendienteReclamar", 1);
            PlayerPrefs.Save();
            SceneManager.LoadScene(1);
        }
    }
   
}   
