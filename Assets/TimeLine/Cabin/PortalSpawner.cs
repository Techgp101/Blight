using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PortalSpawner : MonoBehaviour
{
    [SerializeField] GameObject portalPrefab, smoke;

    public void SpawnPortal()
    {
        GameObject clon = Instantiate(portalPrefab);
        clon.transform.position = transform.position;
        //StartCoroutine(DestroyPortal(clon));
    }

    IEnumerator DestroyPortal(GameObject clon)
    {
        yield return new WaitForSeconds(7f);
        clon.SetActive(false);
    }
    public void SpawnSmoke()
    {
        GameObject clon = Instantiate(smoke);
        clon.transform.position = transform.position + new Vector3(0,3,0);
        StartCoroutine(DestroyPortal(clon));
    }
}
