using UnityEngine;

public class target : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public float velocidadHaciaTarget;
    public Transform targe;
    public Rigidbody rb;
    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("target");
            targe = other.transform;
            rb.linearVelocity = Vector3.zero; 
            Vector3 direccion = (targe.position - transform.position).normalized;
            rb.AddForce(direccion * velocidadHaciaTarget , ForceMode.VelocityChange);
        }
    }
}
