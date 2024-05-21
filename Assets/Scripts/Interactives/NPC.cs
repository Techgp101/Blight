using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NPC : Interactive
{
    [SerializeField] private GameManagerSO gmSO;

    private DetectionSystem currentInteractor;

    [SerializeField] private GameObject textCanvas;
    [SerializeField] private TMP_Text canvasText;
    [SerializeField] private string textToSay;
    [SerializeField] private float textSpeed;
    [SerializeField] private float timeToRead;

    private void OnEnable()
    {
        gmSO.InteractionEnded += GmSO_InteractionEnded;
    }

    private void GmSO_InteractionEnded()
    {
        currentInteractor = null;
    }

    public override void Interact(DetectionSystem interactor)
    {
        currentInteractor = interactor;
        textCanvas.SetActive(true);
        canvasText.text = string.Empty;
        StartCoroutine(TextCorrutine());
    }

    IEnumerator TextCorrutine()
    {
        char[] caracteresSeparados = textToSay.ToCharArray();
        for(int i = 0; i < caracteresSeparados.Length; i++)
        {
            canvasText.text += caracteresSeparados[i];
            yield return new WaitForSeconds(textSpeed);
        }
        yield return new WaitForSeconds(timeToRead);
        textCanvas.SetActive(false);
        gmSO.EndOfInteraction();
    }

    private void OnDisable()
    {
        gmSO.InteractionEnded -= GmSO_InteractionEnded;
    }
}
