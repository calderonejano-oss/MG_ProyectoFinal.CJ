using Unity.Mathematics;
using UnityEngine;


public class BalaDaño : MonoBehaviour
{
    public GameObject efectodeexplosion;
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy")||collision.gameObject.CompareTag("Rock"))
        {   
            Instantiate(efectodeexplosion,transform.position,quaternion.identity);
            Destroy(gameObject);
        }
    }
}
