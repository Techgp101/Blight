using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static Cinemachine.CinemachineImpulseManager.ImpulseEvent;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed;
    //private  Rigidbody rb;
    //private SpriteRenderer sr;
    [SerializeField] private Animator animator;

    private Vector3 input;
    private Vector3 directionMov;
    private Vector3 verticalMovement;

    [SerializeField] private float gravityFactor;

    [SerializeField] private bool walking = false, menuOpened = false;// door1 = false, door2 = false;
    //[SerializeField] private bool canMove = true;
    [SerializeField] private GameObject menuPanel; 
    //[SerializeField] private GameObject eCanvas, panelBossFight;
    [SerializeField] private SceneTransition sceneTr;

    [SerializeField] private GameManagerSO gmSO;

    //erializeField] private InventorySO itemsInventory;

    [SerializeField] private DataControllerSO dataCtrlSO;

    CharacterController chController;

    private MyControlls controlls;

    public DataControllerSO DataCtrlSO { get => dataCtrlSO; set => dataCtrlSO = value; }
    //public bool CanMove { get => canMove; set => canMove = value; }

    private void Awake()
    {
        chController= GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        controlls = new MyControlls();

        controlls.GameplayOoC.Enable();
        controlls.GameplayOoCMenu.Enable();

        controlls.GameplayOoC.Move.performed += Move_performed;
        controlls.GameplayOoC.Move.canceled += Move_canceled;

        controlls.GameplayOoCMenu.OpenMenu.started += OpenMenu_started;

    }


    private void Move_performed(InputAction.CallbackContext ctx)
    {
        input = ctx.ReadValue<Vector2>();
    }
    private void Move_canceled(InputAction.CallbackContext ctx)
    {
        input = ctx.ReadValue<Vector2>();
    }
    private void OpenMenu_started(InputAction.CallbackContext obj)
    {
        if (menuOpened == false)
        {
            controlls.GameplayOoC.Disable();
            menuOpened = true;
            menuPanel.SetActive(true);
        }
        else
        {
            controlls.GameplayOoC.Enable();
            menuOpened = false;
            menuPanel.SetActive(false);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        dataCtrlSO.CurrentPlayerZone = 1;
        transform.position = dataCtrlSO.PlayerPosition + new Vector3(0, 0.5f,0);
    }

    // Update is called once per frame
    void Update()
    {
        directionMov = new Vector3(input.x, 0, input.y);
        //Debug.Log(directionMov + "  " + input.x + "  " + input.y);
        chController.Move(directionMov * input.magnitude * speed * Time.deltaTime);
        ApplyGravity();

        SetAnimantor();
    }

    void SetAnimantor()
    {
        if (input.magnitude == 0)
        {
            walking = false;
        }
        else
        {
            walking = true;
        }

        animator.SetBool("walking", walking);
        animator.SetFloat("x", input.x);
    }

    void ApplyGravity()
    {
        verticalMovement.y += Physics.gravity.y * gravityFactor * Time.deltaTime;
        chController.Move(verticalMovement * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {

    }

    private void OnTriggerExit(Collider other)
    {

    }


    public void EnabledDisabledControlls(bool active)
    {
        if(active)
        {
            controlls.GameplayOoC.Enable();
            controlls.GameplayOoCMenu.Enable();
        }
        else
        {
            controlls.GameplayOoC.Disable();
            controlls.GameplayOoCMenu.Disable();
        }
    }
    private void OnDisable()
    {
        controlls.GameplayOoC.Move.performed -= Move_performed;
        controlls.GameplayOoC.Move.canceled -= Move_canceled;

        controlls.GameplayOoCMenu.OpenMenu.started -= OpenMenu_started;
    }

}
