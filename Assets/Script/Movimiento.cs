using UnityEngine;

public class Movimiento : MonoBehaviour
{
    public Rigidbody rb;
    [SerializeField]private float speed;
    [SerializeField]private float life;
    [SerializeField]private float ForceImpulso;
    [SerializeField, TextArea]private string TextDescripcion;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        
    }
}
