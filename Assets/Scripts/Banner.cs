using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Banner : MonoBehaviour
{
    [SerializeField] float limit1, speed;
    void Update()
    {
        BannerMovement();
    }

    void BannerMovement()
    {
        transform.eulerAngles += new Vector3(1, 0, 0) * speed * Time.deltaTime;
        if(transform.eulerAngles.x > limit1 || transform.eulerAngles.x < -limit1)
        {
            speed *= -1;
        }
    }
}
