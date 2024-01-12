using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BORRAR : MonoBehaviour
{
    [SerializeField] private GameManager gM;
    private int vidasActuales;
    private void Awake()
    {
        //Cargas datos del gM
        vidasActuales = gM.VIDAS;
    }
    // Start is called before the first frame update
    void Start()
    {
        gM.PlayerDanhado();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDestroy()
    {
        //Guardar datos en el gM.
        gM.VIDAS = vidasActuales;
    }
}
