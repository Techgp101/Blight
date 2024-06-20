using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RayoSpawner : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] GameObject rayoPrefab, humoPrefab;
    public void SpawnRayo()
    {
        GameObject clon = Instantiate(rayoPrefab);
        clon.transform.position = transform.position;
    }

    public void SpawnHumo()
    {
        GameObject clon = Instantiate(humoPrefab);
        clon.transform.position = transform.position + new Vector3(0, -13, 0);
    }
}
