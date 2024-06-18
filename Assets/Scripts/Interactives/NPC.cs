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
    [SerializeField] private TMP_Text nameCanvasText;
    //[SerializeField] private string textToSay;
    [SerializeField] private string npcName;
    [SerializeField] private List<string> phraseList = new List<string>();
    [SerializeField] private List<string> distinctPhraseList = new List<string>();
    [SerializeField, Range(0,3)] private int exclusivePhraseIndex;
    [SerializeField] private int indexToExclsuive;

    [SerializeField] private float textSpeed;
    [SerializeField] private float timeToRead;

    private void OnEnable()
    {
        gmSO.InteractionEnded += GmSO_InteractionEnded;
        gmSO.TalkIndex += GmSO_TalkIndex;
    }

    private void GmSO_TalkIndex(int obj)
    {
        indexToExclsuive = obj;
    }

    private void GmSO_InteractionEnded()
    {
        currentInteractor = null;
    }

    private void Start()
    {
        nameCanvasText.text = npcName;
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
        if(indexToExclsuive == exclusivePhraseIndex)
        {
            for (int i = 0; i < distinctPhraseList.Count; i++)
            {
                canvasText.text = string.Empty;
                char[] caracteresSeparados = distinctPhraseList[i].ToCharArray();
                for (int j = 0; j < caracteresSeparados.Length; j++)
                {
                    canvasText.text += caracteresSeparados[j];
                    yield return new WaitForSeconds(textSpeed);
                }
                yield return new WaitForSeconds(timeToRead);
            }
        }
        else
        {
            for(int i = 0; i < phraseList.Count; i++)
            {
                canvasText.text = string.Empty;
                char[] caracteresSeparados = phraseList[i].ToCharArray();
                for(int j = 0; j < caracteresSeparados.Length; j++)
                {
                    canvasText.text += caracteresSeparados[j];
                    yield return new WaitForSeconds(textSpeed);
                }
                yield return new WaitForSeconds(timeToRead);
            }
        }
        textCanvas.SetActive(false);
        gmSO.EndOfInteraction();
    }

    private void OnDisable()
    {
        gmSO.InteractionEnded -= GmSO_InteractionEnded;
    }
}
