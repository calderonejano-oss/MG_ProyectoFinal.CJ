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
    float RollInput;
    float UpYUnderInput;

    public float lookRateSpeed = 90f;
    private Vector2 lookInput, screenCenter, mouseDistance;

    [Header("Aceleración")]
    [SerializeField] private float Acceleration;
    [SerializeField] private float AccelerationSide;
    [SerializeField] private float Acceleratio;

    [SerializeField,TextArea] private string Descripcion;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.None;
    }
    void Start()
    {
        screenCenter.x = Screen.width * .5f;
        screenCenter.y = Screen.height * .5f;
    }

    void Update()
    {
        lookInput.x = Input.mousePosition.x;
        lookInput.y = Input.mousePosition.y;
        mouseDistance.x = (lookInput.x - screenCenter.x) / screenCenter.x;  
        mouseDistance.y = (lookInput.y - screenCenter.y) / screenCenter.y;
        mouseDistance = Vector2.ClampMagnitude(mouseDistance, 1f);
        transform.Rotate(-mouseDistance.y * lookRateSpeed * Time.deltaTime, mouseDistance.x * lookRateSpeed * Time. deltaTime, 0f, Space.Self);

       horizontal = Input.GetAxis("Horizontal");
       vertical = Input.GetAxis("Vertical");
       RollInput = Input.GetAxis("Roll");
       UpYUnderInput = Input.GetAxis("Up&Under");
    }

    void FixedUpdate()
    {
        rb.AddForce(rb.transform.TransformDirection(Vector3.forward) * vertical * Speed * Time.deltaTime, ForceMode.VelocityChange);
        rb.AddForce(rb.transform.TransformDirection(Vector3.right) * horizontal * Speed * Time.deltaTime, ForceMode.VelocityChange);
        rb.AddForce(rb.transform.TransformDirection(Vector3.down) * UpYUnderInput * SpeedUpUnder * Time.deltaTime, ForceMode.VelocityChange);
        rb.AddTorque(rb.transform.forward * SpeedRoll * RollInput * Time.deltaTime, ForceMode.VelocityChange);
    }
}
