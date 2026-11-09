using System;
using Unity.VisualScripting;
using UnityEngine;

public class Movimiento : MonoBehaviour
{
    public Rigidbody rb;

    [Header("Velocidad")]
    [SerializeField] private float Speed;
    [SerializeField] private float SpeedSide;
    [SerializeField] private float SpeedRoll;
    [SerializeField] private float SpeedUpUnder;
    [SerializeField] private float SpeedCamare;

    // Input
    float horizontal;
    float vertical; 
    float RollInput;
    float UpYUnderInput;
    float mouseInputX;
    float mouseInputY;

    [Header("Sprint")]
    [SerializeField] private float ForceSprint;
    [SerializeField] private float SpeedMultiplicar;
    [Header("Dash Lateral y Giro")]
    [SerializeField] private float sideDashForce = 20f;     // Fuerza del impulso lateral
    
    [SerializeField,TextArea] private string Descripcion;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void Start()
    {
       
    }

    void Update()
    {
        
        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");
        RollInput = Input.GetAxis("Roll");
        UpYUnderInput = Input.GetAxis("Up&Under");
        mouseInputX = Input.GetAxis("Mouse X");
        mouseInputY = Input.GetAxis("Mouse Y");

        rb.AddTorque(rb.transform.right * SpeedCamare * mouseInputY * -1 *Time.deltaTime, ForceMode. VelocityChange); 
        rb.AddTorque(rb.transform.up * SpeedCamare * mouseInputX * Time.deltaTime, ForceMode. VelocityChange);
    }

    void FixedUpdate()
    {
        rb.AddForce(rb.transform.TransformDirection(Vector3.forward) * vertical * Speed * Time.deltaTime, ForceMode.VelocityChange);
        rb.AddForce(rb.transform.TransformDirection(Vector3.right) * horizontal * Speed * Time.deltaTime, ForceMode.VelocityChange);
        rb.AddForce(rb.transform.TransformDirection(Vector3.down) * UpYUnderInput * SpeedUpUnder * Time.deltaTime, ForceMode.VelocityChange);
        rb.AddTorque(rb.transform.forward * SpeedRoll * RollInput * Time.deltaTime, ForceMode.VelocityChange);
    }
    void sprintW()
    {
        if (Input.GetKey(KeyCode.LeftShift)&& Input.GetKey(KeyCode.W))
        {
            rb.AddForce(rb.transform.TransformDirection(Vector3.forward)*vertical*Speed*SpeedMultiplicar*Time.deltaTime,ForceMode.Impulse);
            Debug.Log("sprinthecho");
        }
    }
    void SprintRoll()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift)&&Input.GetKeyDown(KeyCode.A))
        {
            // Impulso físico seco hacia la izquierda local (-transform.right)
            rb.AddForce(-rb.transform.TransformDirection(Vector3.right) * sideDashForce, ForceMode.Impulse);
            
            // Sumamos un golpe de giro al roll local para que la nave se incline al esquivar
            RollInput += 35f; 
            Debug.Log("izquierda");
            
        }

        if (Input.GetKeyDown(KeyCode.LeftShift)&&Input.GetKeyDown(KeyCode.D))
        {
            // Impulso físico seco hacia la derecha local (transform.right)
            rb.AddForce(rb.transform.TransformDirection(Vector3.right) * sideDashForce, ForceMode.Impulse);
            
            // Sumamos un golpe de giro contrario al roll local
            RollInput -= 35f; 
               Debug.Log("derecha");
        
        }
    }
}
