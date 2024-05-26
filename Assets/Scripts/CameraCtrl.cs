using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraCtrl : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("cameraCull"))
        {
            //other.gameObject.SetActive(false);
            other.GetComponent<SpriteRenderer>().enabled = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("cameraCull"))
        {
            //other.gameObject.SetActive(true);
            other.GetComponent<SpriteRenderer>().enabled = true;
        }
    }
}
