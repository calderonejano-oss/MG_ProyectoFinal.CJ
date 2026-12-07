using UnityEngine;

public class BalaDaño : MonoBehaviour
{

    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionEnter(Collision collision) 
    {
        if (collision.gameObject.CompareTag("Enemy")||collision.gameObject.CompareTag("Rock"))
        {   
            Destroy(gameObject);
        }
    }
}
