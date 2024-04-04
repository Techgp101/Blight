using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static Cinemachine.CinemachineImpulseManager.ImpulseEvent;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed;
    private  Rigidbody rb;
    private SpriteRenderer sr;
    [SerializeField] private Animator animator;

    private Vector3 input;
    private Vector3 directionMov;
    private Vector3 verticalMovement;

    [SerializeField] private float gravityFactor;

    [SerializeField] private bool walking = false, door1 = false, door2 = false;
    [SerializeField] private bool canMove = true;

    [SerializeField] private GameObject eCanvas, panelBossFight;
    [SerializeField] private SceneTransition sceneTr;

    [SerializeField] private DataControllerSO dataCtrlSO;

    CharacterController chController;

    private MyControlls controlls;

    public DataControllerSO DataCtrlSO { get => dataCtrlSO; set => dataCtrlSO = value; }
    public bool CanMove { get => canMove; set => canMove = value; }

    private void Awake()
    {
        chController= GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        controlls = new MyControlls();

        controlls.GameplayOoC.Enable();

        controlls.GameplayOoC.Move.performed += Move_performed;
        controlls.GameplayOoC.Move.canceled += Move_canceled;
    }

    private void Move_performed(InputAction.CallbackContext ctx)
    {
        input = ctx.ReadValue<Vector2>();
    }
    private void Move_canceled(InputAction.CallbackContext ctx)
    {
        input = ctx.ReadValue<Vector2>();
    }
    // Start is called before the first frame update
    void Start()
    {
        //rb = gameObject.GetComponent<Rigidbody>();

        dataCtrlSO.CurrentPlayerZone = 1;
        transform.position = dataCtrlSO.PlayerPosition + new Vector3(0, 0.5f,0);

        canMove = true;
    }

    // Update is called once per frame
    void Update()
    {
        if(canMove)
        {
            Move();
        }
        directionMov = new Vector3(input.x, 0, input.y);
        //Debug.Log(directionMov + "  " + input.x + "  " + input.y);
        chController.Move(directionMov * input.magnitude * speed * Time.deltaTime);
        ApplyGravity();

        SetAnimantor2();

        if(door1)
        {
            if(Input.GetKeyDown(KeyCode.E))
            {
                canMove = false;

                dataCtrlSO.GotKey = true;
                dataCtrlSO.CurrentPlayerZone = 2;
                dataCtrlSO.PlayerPosition = transform.position;

                sceneTr.FadeToScene("CombatScene");
            }
        }

        if(door2 && dataCtrlSO.GotKey == true)
        {
            if(Input.GetKeyDown(KeyCode.E))
            {
                canMove = false;

                dataCtrlSO.CurrentPlayerZone = 3;
                dataCtrlSO.PlayerPosition = transform.position;

                sceneTr.FadeToScene("CombatScene");
            }            
        }

        if(door1 || door2)
        {
            eCanvas.SetActive(true);
        }
        else
        {
            eCanvas.SetActive(false);
        }
    }

    void Move()
    {
        //x = Input.GetAxisRaw("Horizontal");
        //y = Input.GetAxisRaw("Vertical");
        //directionMov = new Vector3(x, 0, y);
        //rb.velocity = directionMov.normalized * speed;
    }

    void SetAnimantor2()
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
        if(other.CompareTag("SnowTrigger"))
        {
            door1 = true;
        }
        if (other.CompareTag("SnowTrigger2"))
        {
            door2 = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("SnowTrigger"))
        {
            door1 = false;
        }
        if (other.CompareTag("SnowTrigger2"))
        {
            door2 = false;
        }
    }
}
