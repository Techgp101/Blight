using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static Cinemachine.CinemachineImpulseManager.ImpulseEvent;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed;
    //private  Rigidbody rb;
    private SpriteRenderer sr;
    [SerializeField] private Animator animator;

    [SerializeField] private Vector3 input;
    [SerializeField] private Vector3 directionMov;
    private Vector3 verticalMovement;
    [SerializeField] private float lastXinput;

    [SerializeField] private float gravityFactor;

    [SerializeField] private bool walking = false, menuOpened = false;// door1 = false, door2 = false;

    [SerializeField] private List<AnimatorOverrideController> animOverrides = new List<AnimatorOverrideController>();
    [SerializeField] private int animOverrsIndex = 0;

    [SerializeField] private int currentZone;

    //[SerializeField] private bool canMove = true;
    [SerializeField] private GameObject menuPanel; 
    //[SerializeField] private GameObject eCanvas, panelBossFight;
    [SerializeField] private SceneTransition sceneTr;

    [SerializeField] private GameManagerSO gmSO;

    //erializeField] private InventorySO itemsInventory;

    [SerializeField] private DataControllerSO dataCtrlSO;
    [SerializeField] private float contadorFake = 0;

    CharacterController chController;

    private MyControlls controlls;

    [SerializeField] SceneTransition sceneTrans;

    [SerializeField] private GameObject Cam1, Cam2;

    public DataControllerSO DataCtrlSO { get => dataCtrlSO; set => dataCtrlSO = value; }
    public Vector3 Input { get => input; set => input = value; }
    public bool MenuOpened { get => menuOpened; set => menuOpened = value; }

    //public bool CanMove { get => canMove; set => canMove = value; }

    private void Awake()
    {
        chController= GetComponent<CharacterController>();
        sr = GetComponent<SpriteRenderer>();
        
    }

    private void OnEnable()
    {
        controlls = new MyControlls();

        controlls.GameplayOoC.Enable();
        controlls.GameplayOoCMenu.Enable();

        controlls.GameplayOoC.Move.performed += Move_performed;
        controlls.GameplayOoC.Move.canceled += Move_canceled;
        controlls.GameplayOoC.NextIndex.started += NextIndex_started;
        controlls.GameplayOoC.PreviousIndex.started += PreviousIndex_started;

        controlls.GameplayOoCMenu.OpenMenu.started += OpenMenu_started;

    }

    private void PreviousIndex_started(InputAction.CallbackContext obj)
    {
        animOverrsIndex--;
        if(animOverrsIndex < 0)
        {
            animOverrsIndex = animOverrides.Count - 1;
        }
        UpdateAnimator();
        gmSO.IndexTalk(animOverrsIndex);
    }

    private void NextIndex_started(InputAction.CallbackContext obj)
    {
        animOverrsIndex++;
        if (animOverrsIndex > animOverrides.Count - 1)
        {
            animOverrsIndex = 0;
        }
        UpdateAnimator();
        gmSO.IndexTalk(animOverrsIndex);
    }

    private void Move_performed(InputAction.CallbackContext ctx)
    {
        input = ctx.ReadValue<Vector2>();
        lastXinput = input.x;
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
            //controlls.GameplayOoCInteract.Disable();
            menuOpened = true;
            menuPanel.SetActive(true);
        }
        else
        {
            controlls.GameplayOoC.Enable();
            //controlls.GameplayOoCInteract.Enable();
            menuOpened = false;
            menuPanel.SetActive(false);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        //dataCtrlSO.CurrentPlayerZone = 1;
        //LoadBackInTheMap();
        //StartCoroutine(LoadBackInTheMap());
        LoadBackInTheMap();
    }

    // Update is called once per frame
    void Update()
    {
        directionMov = new Vector3(input.x, 0, input.y);
        //Debug.Log(directionMov + "  " + input.x + "  " + input.y);
        chController.Move(directionMov * input.magnitude * speed * Time.deltaTime);
        ApplyGravity();

        SetAnimantor();
        contadorFake += Time.deltaTime;
        if(contadorFake > 11)
        {
            contadorFake = 4.5f;
        }
    }

    private void FixedUpdate()
    {
        if(contadorFake > 5 && contadorFake < 10)
        {
            dataCtrlSO.PlayerPosition = transform.localPosition;
            //dataCtrlSO.PlayerPosition.y = transform.position.x;
        }
    }

    void UpdateAnimator()
    {
        animator.runtimeAnimatorController = animOverrides[animOverrsIndex];
    }

    void SetAnimantor()
    {
        if (input.magnitude == 0)
        {
            walking = false;
            if(lastXinput > 0)
            {
                sr.flipX = false;
            }
            else if(lastXinput < 0)
            {
                sr.flipX = true;
            }
        }
        else
        {
            sr.flipX = false;
            walking = true;
        }
        //if(input.x > 0)
        //{
        //    sr.flipX = false;
        //}
        //else if(input.x < 0)
        //{
        //    sr.flipX = true;
        //}

        animator.SetBool("walking", walking);
        animator.SetFloat("x", input.x);
        animator.SetFloat("y", directionMov.z);
    }

    void ApplyGravity()
    {
        verticalMovement.y += Physics.gravity.y * gravityFactor * Time.deltaTime;
        chController.Move(verticalMovement * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("LoadCastle"))
        {
            sceneTrans.FadeToScene("CastleScene");
        }
        if(other.CompareTag("CameraChange"))
        {
            if(Cam2.activeSelf)
            {
                Cam2.SetActive(false);
            }
            else
            {
                Cam2.SetActive(true);
            }
        }
        if (other.CompareTag("LoadWindmill"))
        {
            sceneTrans.FadeToScene("MolinoScene");
        }
        if (other.CompareTag("LoadCabin"))
        {
            sceneTrans.FadeToScene("CabinScene");
        }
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
        controlls.GameplayOoC.NextIndex.started -= NextIndex_started;
        controlls.GameplayOoC.PreviousIndex.started -= PreviousIndex_started;

        controlls.GameplayOoCMenu.OpenMenu.started -= OpenMenu_started;
    }

    //public void SaveMapLocation()
    //{
    //    dataCtrlSO.PlayerPosition = transform.position;
    //}

    private void LoadBackInTheMap()
    {
        if(currentZone == 3)
        {
            if(dataCtrlSO.HaveBeenInForest)
            {
                transform.position = dataCtrlSO.PlayerPosition + new Vector3(0, 2, 0);
            }
            else
            {
                transform.position = dataCtrlSO.ogPositionForest;
                dataCtrlSO.HaveBeenInForest = true;
            }
        }
        else if(currentZone == 6)
        {
            if (dataCtrlSO.HaveBeenInSnow)
            {
                transform.position = dataCtrlSO.PlayerPosition + new Vector3(0, 2, 0);
            }
            else
            {
                transform.position = dataCtrlSO.ogPositionSnow;
                dataCtrlSO.HaveBeenInSnow = true;
            }
        }
        else if(currentZone == 9)
        {
            if (dataCtrlSO.HaveBeenInRedSnow)
            {
                transform.position = dataCtrlSO.PlayerPosition + new Vector3(0, 2, 0);
            }
            else
            {
                transform.position = dataCtrlSO.ogPositionRedSnow;
                dataCtrlSO.HaveBeenInRedSnow = true;
            }
        }
    }
}
