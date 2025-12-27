using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawn : MonoBehaviour
{
    public GameObject[] Lempar;
    public Transform[] Loc;
    private float jeda = 3f;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(LemparBarang());
    }

    IEnumerator LemparBarang()
    {
        int loc_rand = Random.Range(0, Loc.Length);
        int lempar_rand = Random.Range(0, Lempar.Length);

        Instantiate(Lempar[lempar_rand], Loc[loc_rand].position, Quaternion.identity);
        yield return new WaitForSeconds(jeda);
        jeda -= 0.01f;

        StartCoroutine(LemparBarang());
    }
}
