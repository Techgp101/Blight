using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DirectionSign : Interactive
{

    [SerializeField] private GameManagerSO gmSO;

    [SerializeField] private string textoToSaySing;

    private DetectionSystem currentInteractor;

    private void OnEnable()
    {
        gmSO.InteractionEnded += GmSO_InteractionEnded; ;
    }

    private void GmSO_InteractionEnded()
    {
        currentInteractor = null;
    }

    public override void Interact(DetectionSystem interactor)
    {
        currentInteractor = interactor;

        StartCoroutine(CorrutinaPrueba());
    }
    private IEnumerator CorrutinaPrueba()
    {
        gmSO.ShowObjectCanvas(textoToSaySing);
        yield return new WaitForSeconds(2.5f);
        gmSO.EndOfInteraction();
    }

    private void OnDisable()
    {
        gmSO.InteractionEnded -= GmSO_InteractionEnded;
    }
}
