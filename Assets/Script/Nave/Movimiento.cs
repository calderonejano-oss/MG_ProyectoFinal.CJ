using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Movimiento : MonoBehaviour
{
    public Rigidbody rb;
    
    public NaveSeleccionada naveSeleccionada;

    [Header("Velocidad")]
    [SerializeField] private float Speed;
    [SerializeField] private float SpeedSide;
    [SerializeField] private float SpeedRoll;
    [SerializeField] private float SpeedUpUnder;
    [SerializeField] private float SpeedCamare;
    [SerializeField] private float SpeedAceleration;

    // Input
    float horizontal;
    float vertical; 
    float RollInput;
    float UpYUnderInput;
    float mouseInputX;
    float mouseInputY;

    [Header("Dash")]
    [SerializeField] private float ForceDash;
    [SerializeField] private float ForcedashS;

    [Header("Dash Lateral y Giro")]
    [SerializeField] private float sideDashForce;    
    [SerializeField] private float DurationDashAceleration;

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
        if (Input.GetKeyDown(KeyCode.LeftShift)&& Input.GetKey(KeyCode.W)){StartCoroutine(sprintW());}
        if (Input.GetKeyDown(KeyCode.LeftShift)&& Input.GetKey(KeyCode.A)){DashA();}
        if (Input.GetKeyDown(KeyCode.LeftShift)&& Input.GetKey(KeyCode.D)){DashD();}
        if (Input.GetKeyDown(KeyCode.LeftShift)&& Input.GetKey(KeyCode.S)){sprintS();}
    }

    void FixedUpdate()
    {
        rb.AddForce(rb.transform.TransformDirection(Vector3.forward) * vertical * Speed*Time.deltaTime, ForceMode.VelocityChange);
        rb.AddForce(rb.transform.TransformDirection(Vector3.right) * horizontal * Speed*Time.deltaTime, ForceMode.VelocityChange);
        rb.AddForce(rb.transform.TransformDirection(Vector3.down) * UpYUnderInput * SpeedUpUnder*Time.deltaTime, ForceMode.VelocityChange);
        rb.AddTorque(rb.transform.forward * SpeedRoll * RollInput * Time.deltaTime, ForceMode.VelocityChange);
    }
    IEnumerator sprintW()
    {
        rb.AddForce(gameObject.transform.forward*Speed*sideDashForce,ForceMode.VelocityChange);
        Debug.Log("sprinthecho");
        Speed += SpeedAceleration;
        yield return new WaitForSeconds(DurationDashAceleration);
        Speed -= SpeedAceleration;

    }
    void sprintS()
    {
        rb.AddForce(-gameObject.transform.forward*Speed*sideDashForce,ForceMode.VelocityChange);
        Debug.Log("sprinthecho");
    }
    void DashA()
    {
        rb.AddForce(-gameObject.transform.right*Speed*sideDashForce,ForceMode.VelocityChange);
        Debug.Log("DashA");
        StartCoroutine(GirarRoll(-360f, 0.5f)); 
        
    }
    void DashD()
    {
        rb.AddForce(gameObject.transform.right*Speed*ForcedashS,ForceMode.VelocityChange);
        Debug.Log("DashD");
        StartCoroutine(GirarRoll(360f, 0.5f)); 
    }
    IEnumerator GirarRoll(float anguloTotal, float duracion)
    {
        Transform modeloActual = naveSeleccionada.naveInstanciada.transform;
        float tiempoElapsed = 0f;
        Quaternion rotacionInicial = modeloActual.localRotation;

        while (tiempoElapsed < duracion)
        {
            float anguloActual = Mathf.Lerp(0f, anguloTotal, tiempoElapsed / duracion);
            modeloActual.localRotation = rotacionInicial * Quaternion.Euler(0f, 0f, -anguloActual);
            tiempoElapsed += Time.deltaTime;
            yield return null;
        }
        modeloActual.localRotation = rotacionInicial;
    }
}
