using UnityEngine;

public class ReclamarMenu : MonoBehaviour
{
   public GameObject canvasReclamar;
    public GameObject[] textosMision;
    public int[] recompensasMision;
    public Monedas scriptMonedas;
    public Misiones misiones;

    public int mision;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        canvasReclamar.SetActive(false);

        if (PlayerPrefs.GetInt("pendienteReclamar", 0) == 1)
        {
            MostrarCanvasReclamar();
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Time.timeScale = 1f;
        }
    }

    public void MostrarCanvasReclamar()
    {
        mision = PlayerPrefs.GetInt("misionseleccionada", 0);

        for (int i = 0; i < textosMision.Length; i++)
        {
            textosMision[i].SetActive(i == mision);
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
        canvasReclamar.SetActive(true);
    }

    public void BotonReclamar()
    {
        int premio = recompensasMision[mision];
        scriptMonedas.SumarMonedas(premio);

        PlayerPrefs.SetInt("pendienteReclamar", 0);
        PlayerPrefs.Save();

        canvasReclamar.SetActive(false);
       Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
        misiones.CompletarMision();
    }
}
