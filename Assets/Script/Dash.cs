using System.Collections;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Rendering;

public class Dash : MonoBehaviour
{
    [Header("Referencias")]
   private Rigidbody rb;
   public Movimiento movimiento;
   public Transform orientation;
   public Transform cam;

    [Header("Configuración de Dash")]
    public float dashForce;       
    public float dashDuration;   
    public float dashCooldown;     

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        movimiento = GetComponent<Movimiento>();
    }

    void Update()
    {
     
    }
    void dash()
    {
    
    }
}
