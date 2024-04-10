using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chest : Interactive
{
    [SerializeField] private GameManagerSO gmSO;

    //[SerializeField] private string chestText;

    [SerializeField] private ItemSO itemGiven;

    private DetectionSystem currentInteractor;
    // Start is called before the first frame update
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
        Debug.Log("He interactuado con esto " + this.gameObject.name);

        currentInteractor = interactor;

        StartCoroutine(CorrutinaPrueba());

    }

    private IEnumerator CorrutinaPrueba()
    {
        gmSO.ShowObjectCanvas("You obtained a " + itemGiven.ItemType1.ToString());
        gmSO.ObtainItem(itemGiven);
        yield return new WaitForSeconds(3);
        gmSO.EndOfInteraction();
    }

    private void OnDisable()
    {
        gmSO.InteractionEnded -= GmSO_InteractionEnded;
    }
}
