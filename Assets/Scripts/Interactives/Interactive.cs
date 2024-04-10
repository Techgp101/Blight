using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Interactive : MonoBehaviour
{
    [SerializeField] private GameObject localCanvas;

    public abstract void Interact(DetectionSystem interactor);

    public void ChangeIconState(bool state)
    {
        localCanvas.SetActive(state);
    }
}
