using UnityEngine;

public class EnemigosMov : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public enum EstadoEnemigo
    {
        Esperando,
        Persiguiendo
    }
    public EstadoEnemigo estadoActual = EstadoEnemigo.Esperando;

    public Transform objetivo;
    public float velocidad = 6f;
    public float velocidadGiro = 5f;
    public float fuerzaSubirBajar = 2f;
    public float frecuenciaSubirBajar = 2f;
    public float fuerzaCostados = 2f;
    public float frecuenciaCostados = 1.5f;

    void Update()
    {
        if(estadoActual == EstadoEnemigo.Persiguiendo)
        {
            EnemigoMov();
        }
        else estadoActual = EstadoEnemigo.Esperando;
    }
    public void EnemigoMov()
    {
        Vector3 direccionJugador = (objetivo.position - transform.position).normalized;

        Quaternion rotacionDeseada = Quaternion.LookRotation(direccionJugador);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotacionDeseada, velocidadGiro * Time.deltaTime);

        float subidaBajada = Mathf.Sin(Time.time * frecuenciaSubirBajar) * fuerzaSubirBajar;
        float costados = Mathf.Cos(Time.time * frecuenciaCostados) * fuerzaCostados;

        Vector3 movimientoExtra = (Vector3.up * subidaBajada) + (transform.right * costados);
        transform.position += (direccionJugador * velocidad + movimientoExtra) * Time.deltaTime;

    }
    public void EntrarEnRango()
    {
        Debug.Log("Persishuiendo");
        estadoActual = EstadoEnemigo.Persiguiendo;
    }
   public void SalirDeRango()
    {
        Debug.Log("esperando");
        estadoActual = EstadoEnemigo.Esperando;
    }
}
