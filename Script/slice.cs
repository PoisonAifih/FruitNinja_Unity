using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class slice : MonoBehaviour
{
    public bool IsCutting = false;
    SphereCollider CD;
    Rigidbody rb;
    public AudioSource Slash;

    public float mincutv = 2f;

    Vector2 pvPos;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        CD = GetComponent<SphereCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            StartCutting();
        }
        else if (Input.GetMouseButtonUp(0))
        {
            StopCutting();
        }

        if(IsCutting == true)
        {
            Vector2 position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = position;
            Slash.Play();
        }
    }

    void UpdateCut()
    {
        Vector2 newPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        rb.position = newPos;

        float velocity = (newPos - pvPos).magnitude * Time.deltaTime;
        if (velocity > mincutv)
        {
            CD.enabled = true;
        }
        else
        {
            CD.enabled = false;
        }

        pvPos = newPos;
    }

    void StartCutting()
    {
        IsCutting = true;
        Vector2 position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = position;
        CD.enabled = true;
        Slash.Play();

    }

    void StopCutting()
    {
        IsCutting = false;
        CD.enabled = false;
    }


}
