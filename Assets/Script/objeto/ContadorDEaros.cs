using UnityEngine;
using TMPro;

public class ContadorDEaros : MonoBehaviour
{
    public TMP_Text tMP_Text;
    public int arosActuales;
    public int arosNecesarios;
    public bool objetivoListo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        arosActuales --;
        ActualizarTexto();
    }
    public void SumarAro()
    {
        arosActuales++;
        if (arosActuales >= arosNecesarios)
        {
            arosActuales = arosNecesarios;
            objetivoListo = true;
        }

        ActualizarTexto();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    private void ActualizarTexto()
    {
   
        tMP_Text.text = "Aros: " + arosActuales + " / " + arosNecesarios;
        
    }
}
