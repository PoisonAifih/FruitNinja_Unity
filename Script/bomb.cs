using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bomb : MonoBehaviour
{
    private life idup;
    private song son;
    public GameObject meleduak;

    private void Start()
    {
        idup = FindObjectOfType<life>();
        son = FindObjectOfType<song>();
    }

    void OnCollisionEnter(Collision collider)
    {
        if (collider.gameObject.tag == "blade")
        {
            idup.health -= 1;
            idup.score -= 15;
            Destroy(gameObject);
            son.Bom();
            Instantiate(meleduak, transform.position, meleduak.transform.rotation);
        }

        if (collider.gameObject.tag == "boundary")
        {
            Destroy(gameObject);

        }
    }
}
