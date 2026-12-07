using UnityEngine;

public class TargetDisparo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public float velocidadHaciaTarget;
    public Transform target;
    public Rigidbody rb;
    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy") || other.CompareTag("Rock"))
        {
            Debug.Log("target");
            target = other.transform;
            rb.linearVelocity = Vector3.zero; 
            Vector3 direccion = (target.position - transform.position).normalized;
            rb.AddForce(direccion * velocidadHaciaTarget , ForceMode.VelocityChange);
        }
    }
}
