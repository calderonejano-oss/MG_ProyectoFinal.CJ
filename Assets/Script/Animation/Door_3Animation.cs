using UnityEngine;

public class Door_3Animation : MonoBehaviour
{
    [SerializeField] private Animator puertaAnimator;
    [SerializeField] private string estadoAbrir = "door_3_open";
    [SerializeField] private string estadoCerrar = "door_3_close";

    private void OnTriggerEnter(Collider other)
    {
        puertaAnimator.Play(estadoAbrir);
    }

    private void OnTriggerExit(Collider other)
    {
        puertaAnimator.Play(estadoCerrar);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
