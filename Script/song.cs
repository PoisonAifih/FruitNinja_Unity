using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class song : MonoBehaviour
{
    public AudioSource Explode;
    private void Awake()
    {
        DontDestroyOnLoad(transform.gameObject);
    }

    public void Bom()
    {
        Explode.Play();
    }
}
