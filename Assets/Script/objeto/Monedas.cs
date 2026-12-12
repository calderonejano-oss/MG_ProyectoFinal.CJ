using UnityEngine;
using TMPro;

public class Monedas : MonoBehaviour
{
    public TMP_Text textoMonedas;
    public int monedas;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerPrefs.SetInt("Monedas", monedas);
        PlayerPrefs.Save();
        ActualizarTexto();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ActualizarTexto()
    {
        monedas = PlayerPrefs.GetInt("Monedas", 0);
        textoMonedas.text = monedas.ToString();
    }
    public void SumarMonedas(int cantidad)
    {
        monedas += cantidad;
        PlayerPrefs.SetInt("Monedas", monedas);
        PlayerPrefs.Save();
        ActualizarTexto();
    }
}
