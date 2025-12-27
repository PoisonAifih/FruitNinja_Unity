using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fruit : MonoBehaviour
{

    public GameObject sliced;

    private life idup;

    private void Start()
    {
        idup = FindObjectOfType<life>();
    }
    void OnCollisionEnter(Collision collider)
    {
        if(collider.gameObject.tag == "blade")
        {
            Destroy(gameObject);
            Instantiate(sliced, transform.position, sliced.transform.rotation);

            idup.score += 10;
        }
        if (collider.gameObject.tag == "boundary")
        {
            Destroy(gameObject);

        }
    }


    
}
