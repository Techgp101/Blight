using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DetectionSystem : MonoBehaviour
{
    [SerializeField] private Transform interactionPoint;
    [SerializeField] private float detectionRadius;
    [SerializeField] private LayerMask whatIsInteractive;

    [SerializeField] private GameManagerSO gmSO;

    private MyControlls controlls;
    [SerializeField] private PlayerController myPlayerController;

    private Interactive currentInteractive;
    private bool interacting;

    [SerializeField] private Collider[] colls;

    private void OnEnable()
    {
        controlls = new MyControlls();

        controlls.GameplayOoCInteract.Enable();

        controlls.GameplayOoCInteract.Interact.started += Interact_started;

        gmSO.InteractionEnded += Finish_Interaction;
    }

    private void Interact_started(InputAction.CallbackContext obj)
    {
        if(!myPlayerController.MenuOpened)
        {
            if(currentInteractive != null)
            {
                //myPlayerController.enabled = false;
                //controlls.GameplayOoC.Disable();
                //controlls.GameplayOoCMenu.Disable();
                myPlayerController.EnabledDisabledControlls(false);
                currentInteractive.Interact(this);
                //currentInteractive.ChangeIconState(false);
                interacting = true;
                currentInteractive.ChangeIconState(false);

                controlls.GameplayOoCInteract.Disable();
            }
        }
    }

    private void Finish_Interaction()
    {
        //myPlayerController.enabled = true;
        currentInteractive = null;
        //controlls.GameplayOoC.Enable();
        //controlls.GameplayOoCMenu.Enable();
        //currentInteractive.ChangeIconState(true);
        myPlayerController.EnabledDisabledControlls(true);
        interacting = false;
        //currentInteractive.ChangeIconState(true);

        controlls.GameplayOoCInteract.Enable();
    }

    private void Awake()
    {
        myPlayerController = GetComponent<PlayerController>();
    }

    private void FixedUpdate()
    {
        if(!interacting)
        {
            DetectInteractives();
        }
    }

    private void DetectInteractives()
    {
        //Collider[] colls = Physics.OverlapSphere(interactionPoint.position, detectionRadius, whatIsInteractive);
        colls = Physics.OverlapSphere(interactionPoint.position, detectionRadius, whatIsInteractive);

        if(colls.Length > 0)
        {
            currentInteractive = colls[0].GetComponent<Interactive>();
            currentInteractive.ChangeIconState(true);
        }
        else if(currentInteractive != null)
        {
            currentInteractive.ChangeIconState(false);
            currentInteractive = null;
        }
    }

    private void OnDisable()
    {
        controlls.GameplayOoCInteract.Interact.started -= Interact_started;

        gmSO.InteractionEnded -= Finish_Interaction;
    }

}
