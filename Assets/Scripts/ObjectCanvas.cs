using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ObjectCanvas : MonoBehaviour
{
    [SerializeField] private GameManagerSO gmSO;

    [SerializeField] private GameObject objectPanelGameObject;
    [SerializeField] private TMP_Text panelText;

    private void OnEnable()
    {
        gmSO.ObjectCanvasShowed += GmSO_ObjectCanvasShowed;
        gmSO.InteractionEnded += GmSO_InteractionEnded;
    }

    private void GmSO_ObjectCanvasShowed(string text)
    {
        objectPanelGameObject.SetActive(true);
        panelText.text = text;
    }
    private void GmSO_InteractionEnded()
    {
        objectPanelGameObject.SetActive(false);
        panelText.text = "";
    }

    private void OnDisable()
    {
        gmSO.ObjectCanvasShowed -= GmSO_ObjectCanvasShowed;
        gmSO.InteractionEnded -= GmSO_InteractionEnded;
    }
}
