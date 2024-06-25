using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class ControladorDatosJuego : MonoBehaviour
{
    public DataControllerSO dataCtrller;

    public string archivoGuardado;
    public DatosJuego datosJuego = new DatosJuego();

    [SerializeField] bool extraBool = false;
    //[SerializeField] SceneTransition st;

    public bool ExtraBool { get => extraBool; set => extraBool = value; }

    private void Awake()
    {
        archivoGuardado = Application.dataPath + "/datosJuego.json";
        extraBool = File.Exists(archivoGuardado);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            CargarDatos();
        }
        if (Input.GetKeyDown(KeyCode.G))
        {
            GuardarDatos();
        }
    }

    public void CargarDatos()
    {
        if(File.Exists(archivoGuardado))
        {
            string contenido = File.ReadAllText(archivoGuardado);
            datosJuego = JsonUtility.FromJson<DatosJuego>(contenido);

            Debug.Log("Posicion : " + datosJuego.characterPosition);

            dataCtrller.PlayerPosition = datosJuego.characterPosition;
            dataCtrller.CurrentPlayerZone = datosJuego.zoneToLoad;

            dataCtrller.HaveBeenInForest = datosJuego.beenInForest;
            dataCtrller.HaveBeenInSnow = datosJuego.beenInSnow;
            dataCtrller.HaveBeenInRedSnow = datosJuego.beenInRedSnow;
        }
        else
        {
            Debug.Log("El archivo no existe");
        }
    }

    public void GuardarDatos()
    {
        DatosJuego nuevosDatos = new DatosJuego()
        {
            characterPosition = dataCtrller.PlayerPosition,
            zoneToLoad = dataCtrller.CurrentPlayerZone,

            beenInForest = dataCtrller.HaveBeenInForest,
            beenInSnow = dataCtrller.HaveBeenInSnow,
            beenInRedSnow = dataCtrller.HaveBeenInRedSnow,
        };

        string cadenaJSON = JsonUtility.ToJson(nuevosDatos);

        File.WriteAllText(archivoGuardado, cadenaJSON);

        Debug.Log("Archivo guardado");
    }
}
