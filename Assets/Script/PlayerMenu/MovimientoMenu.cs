using System.Data;
using Unity.Collections;
using UnityEngine;

public class MovimientoMenu : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float speedMov;
    public Rigidbody rg;
    public Transform tr;
    float HorizontalX;
    float VerticalY;
    Vector3 MoveForce;

    [Header("Jump & Raycast")]
    [SerializeField]private KeyCode InputSalto = KeyCode.Space; 
    [SerializeField]private float ForceJump;
    [SerializeField]private float DistanciaRaycats;
    public LayerMask GroundJump;
    [SerializeField]private bool Jump;

    [SerializeField]private KeyCode InputCrouch = KeyCode.LeftControl;
    [SerializeField]private bool crouch;
    [SerializeField]private float smhootCrouch;
    [SerializeField]private float crouchScaleY;
    [SerializeField]private float SpeedCrouch;
    private  Vector3 scaleOrigini;
    private Vector3 scaleCrouch;  
    public GameObject canvaESC;
    private bool esc;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rg = GetComponentInChildren<Rigidbody>();
        rg.freezeRotation = true;
        scaleOrigini = transform.localScale;
        scaleCrouch = new Vector3(scaleOrigini.x, crouchScaleY, scaleOrigini.z);
    }
    public void MyInput()
    {
        // mvimiento
        HorizontalX = Input.GetAxisRaw("Horizontal");
        VerticalY = Input.GetAxisRaw("Vertical");

        // salto
        if (Jump && Input.GetKeyDown(InputSalto))
        {
            rg.AddForce(Vector3.up * ForceJump, ForceMode.Impulse);
        }  

        // agacharse
        crouch = Input.GetKey(InputCrouch);
    }
    void FixedUpdate()
    {
        MoveYCrouch();
    }
    void Update()
    {
        MyInput();
        if (Input.GetKeyDown(KeyCode.Escape) && esc == false)
        {
            canvaESC.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            esc=true;
        }
        else if(Input.GetKeyDown(KeyCode.Escape)&& esc == true)
        {
            canvaESC.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            esc=false;
        }
        // Raycast
        Jump = Physics.Raycast(transform.position, Vector3.down, DistanciaRaycats, GroundJump);
        Color colorRayo = Jump ? Color.green : Color.red;
        Debug.DrawRay(transform.position, Vector3.down * DistanciaRaycats, colorRayo);
    }
    public void MoveYCrouch()
    {
        
        // movimiento
        MoveForce = tr.forward * VerticalY + tr.right * HorizontalX;
        float speed = crouch ? SpeedCrouch : speedMov;
        rg.AddForce(MoveForce.normalized * speed * Time.fixedDeltaTime,ForceMode.VelocityChange);

        // agacharse
        Vector3 escala = crouch ? scaleCrouch : scaleOrigini; 
        transform.localScale = Vector3.Lerp(transform.localScale, escala, Time.fixedDeltaTime * smhootCrouch);    
    }
}
