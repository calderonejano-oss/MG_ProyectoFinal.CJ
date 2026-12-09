using System.Collections;
using UnityEngine;

public class AroDEvelocidad : MonoBehaviour
{
    public Movimiento movimiento;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(movimiento.sprintW());
            ParticleSystem vfx = other.GetComponentInChildren<ParticleSystem>();
            if (vfx != null)
            {
                StartCoroutine(ReproducirVFX(vfx));
            }
        }
    }
    public IEnumerator ReproducirVFX(ParticleSystem vfx)
    {
        vfx.Play();
        yield return new WaitForSeconds(3f);
        vfx.Stop();
    }
}
