using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class destroy_sliced : MonoBehaviour
{
    // Start is called before the first frame update
    void OnCollisionEnter(Collision collider)
    {
       
        if (collider.gameObject.tag == "boundary")
        {
            Destroy(gameObject);

        }
    }
}
