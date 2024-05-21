using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chest : Interactive
{
    [SerializeField] private GameManagerSO gmSO;
    [SerializeField] private ItemSO itemGiven;

    [SerializeField] GameObject chestTopHalf;
    [SerializeField] float rotationTime;

    private DetectionSystem currentInteractor;

    private Animator anim;
    // Start is called before the first frame update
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
        anim = GetComponent<Animator>();
    }

    public override void Interact(DetectionSystem interactor)
    {
        currentInteractor = interactor;

        StartCoroutine(CorrutinaPrueba());
    }

    private IEnumerator CorrutinaPrueba()
    {
        anim.SetTrigger("openTrigger");
        yield return new WaitForSeconds(1f);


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
