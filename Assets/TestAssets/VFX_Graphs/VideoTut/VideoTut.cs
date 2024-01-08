using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VideoTut : MonoBehaviour
{

    [SerializeField] GameObject prefab1, prefab2, prefab3, prefab4, prefab5;

    // Update is called once per frame
    void Update()
    {
        
        if(Input.GetKeyUp(KeyCode.Alpha1))
        {
            Instantiate(prefab1);
        }
        if (Input.GetKeyUp(KeyCode.Alpha2))
        {
            Instantiate(prefab2);
        }
        if (Input.GetKeyUp(KeyCode.Alpha3))
        {
            Instantiate(prefab3);
        }
        if (Input.GetKeyUp(KeyCode.Alpha4))
        {
            Instantiate(prefab4);
        }
        if (Input.GetKeyUp(KeyCode.Alpha5))
        {
            Instantiate(prefab5);
        }
    }
}
