using UnityEngine;

public class MovimientoMenu : MonoBehaviour
{
    [SerializeField] private float speedMov;
    public Rigidbody rg;
    public Transform tr;
    float HorizontalX;
    float VerticalY;
    Vector3 MoveForce;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rg = GetComponent<Rigidbody>();
        rg.freezeRotation = true;
    }
    public void MyInput()
    {
        HorizontalX = Input.GetAxisRaw("Horizontal");
        VerticalY = Input.GetAxisRaw("Vertical");
    }
    void FixedUpdate()
    {
        MoveFirtPlayer();
    }
    void Update()
    {
        MyInput();
    }
    public void MoveFirtPlayer()
    {
        MoveForce = tr.forward * VerticalY + tr.right * HorizontalX;
        rg.AddForce(MoveForce.normalized*speedMov*Time.deltaTime,ForceMode.VelocityChange);
    }
}
