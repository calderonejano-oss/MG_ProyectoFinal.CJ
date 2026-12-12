using System.Collections;
using UnityEngine;

public class AroDEvelocidad : MonoBehaviour
{
    public Movimiento movimiento;
    public ContadorDEaros contadorDEaros;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        contadorDEaros = FindFirstObjectByType<ContadorDEaros>();
        movimiento = FindFirstObjectByType<Movimiento>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            movimiento.activarW();
            ParticleSystem vfx = other.GetComponentInChildren<ParticleSystem>();
            if (vfx != null)
            {
                StartCoroutine(ReproducirVFX(vfx));
            }
            contadorDEaros.SumarAro();
            Destroy(gameObject);
        }
    }
    public IEnumerator ReproducirVFX(ParticleSystem vfx)
    {
        vfx.Play();
        yield return new WaitForSeconds(3f);
        vfx.Stop();
    }
}
