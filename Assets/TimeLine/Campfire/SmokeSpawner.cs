using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmokeSpawner : MonoBehaviour
{
    [SerializeField] GameObject smoke, leaves;
    public void SpawnVFX()
    {
        GameObject clon = Instantiate(smoke);
        clon.transform.position = transform.position;
        GameObject clon2 = Instantiate(leaves);
        clon2.transform.position = transform.position;
    }
}
