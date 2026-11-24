using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class CamaraFirtPerson : MonoBehaviour
{
    [SerializeField]private float sensMouse;
    public Transform tran;
    float rotacionX;
    float rotacionY;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        float MouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensMouse;
        float MouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensMouse;
        rotacionX -= MouseY;
        rotacionY += MouseX;
        rotacionX = Mathf.Clamp(rotacionX,-90,90);
        transform.rotation = Quaternion. Euler(rotacionX, rotacionY, 0);
        tran.rotation = Quaternion.Euler(0, rotacionY, 0);
    }
}
