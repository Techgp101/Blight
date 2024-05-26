using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Aspas : MonoBehaviour
{
    [SerializeField] float aspasSpeed;
    // Update is called once per frame
    void Update()
    {
        transform.transform.localEulerAngles += new Vector3(0, 1, 0) * -aspasSpeed * Time.deltaTime;
    }
}
