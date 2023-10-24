using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EPicCubo : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private UnitSO lobo;

    string name2;
    int vida;
    void Start()
    {
        name2 = lobo.unitName; 
    }

    // Update is called once per frame

}
