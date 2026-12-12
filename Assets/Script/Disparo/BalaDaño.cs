using Unity.Mathematics;
using UnityEngine;


public class BalaDaño : MonoBehaviour
{
    public GameObject efectodeexplosion;
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy")||collision.gameObject.CompareTag("Rock"))
        {   
            GameObject vfx = Instantiate(efectodeexplosion,transform.position,Quaternion.identity);
            Destroy(vfx, 2f);
            Destroy(efectodeexplosion);
        }
    }
}
