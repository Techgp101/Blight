using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HealingNPC : Interactive
{
    [SerializeField] private GameManagerSO gmSO;

    private DetectionSystem currentInteractor;

    [SerializeField] private GameObject textCanvas;
    [SerializeField] private TMP_Text canvasText;
    [SerializeField] private TMP_Text nameCanvasText;
    //[SerializeField] private string textToSay;
    [SerializeField] private string npcName;
    [SerializeField] private List<string> phraseList = new List<string>();
    [SerializeField] private float textSpeed;
    [SerializeField] private float timeToRead;

    [SerializeField] private List<PlayableUnitSO> currentCharList = new List<PlayableUnitSO>();
    [SerializeField] private List<PlayableUnitSO> baseCharList = new List<PlayableUnitSO>();

    private void OnEnable()
    {
        gmSO.InteractionEnded += GmSO_InteractionEnded;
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
        for (int i = 0; i < phraseList.Count; i++)
        {
            canvasText.text = string.Empty;
            char[] caracteresSeparados = phraseList[i].ToCharArray();
            for (int j = 0; j < caracteresSeparados.Length; j++)
            {
                canvasText.text += caracteresSeparados[j];
                yield return new WaitForSeconds(textSpeed);
            }
            yield return new WaitForSeconds(timeToRead);
        }
        HealCharacters();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        textCanvas.SetActive(false);
        gmSO.EndOfInteraction();
    }

    void HealCharacters()
    {
        for(int i = 0; i < currentCharList.Count; i++)
        {
            currentCharList[i].BaseHealth = baseCharList[i].BaseHealth;
            currentCharList[i].Mana = baseCharList[i].Mana;
        }
    }

    private void OnDisable()
    {
        gmSO.InteractionEnded -= GmSO_InteractionEnded;
    }
}
