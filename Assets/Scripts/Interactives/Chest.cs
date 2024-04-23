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
    {/*
        float timer = 0f;

        Quaternion initialRotation = chestTopHalf.transform.rotation;
        Vector3 rotationDirection = new Vector3(0, 0, 60);
        Quaternion finalRotation = Quaternion.LookRotation(rotationDirection);

        while(timer < rotationTime)
        {
            //chestTopHalf.transform.rotation = Quaternion.Slerp(initialRotation, finalRotation, timer/rotationTime);
            //chestTopHalf.transform.eulerAngles += new Vector3(-0.5f, 0, 0);
            Vector3 rotation = new Vector3(-0.75f, 0, 0);
            chestTopHalf.transform.Rotate(rotation);
            timer += Time.deltaTime;
            yield return null;
        }*/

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
