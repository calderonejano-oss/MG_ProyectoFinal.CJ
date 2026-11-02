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

    // Input
    float horizontal;
    float vertical; 
    float mouseInputX;
    float mouseInputY;
    float RollInput;
    float UpYUnderInput;


    [Header("Aceleración")]
    [SerializeField] private float Acceleration;

    [SerializeField,TextArea] private string Descripcion;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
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
    }

    void FixedUpdate()
    {
        rb.AddForce(rb.transform.TransformDirection(Vector3.forward) * vertical * Speed, ForceMode.VelocityChange);
        rb.AddForce(rb.transform.TransformDirection(Vector3.right) * horizontal * Speed, ForceMode.VelocityChange);
        rb.AddForce(rb.transform.TransformDirection(Vector3.down) * UpYUnderInput * SpeedUpUnder, ForceMode.VelocityChange);

        //rb.AddTorque(rb.transform.right * SpeedSide * mouseInputY * -1, ForceMode. VelocityChange); 
        //rb.AddTorque(rb.transform. up * SpeedSide * mouseInputX, ForceMode.VelocityChange); 
        //rb.AddTorque(rb.transform.forward * SpeedRoll * RollInput, ForceMode.VelocityChange);
    }
}
