using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Cinemachine.CinemachineImpulseManager.ImpulseEvent;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed;
    private  Rigidbody rb;
    private SpriteRenderer sr;
    [SerializeField] private Animator animator;

    private float x, y;
    private Vector3 directionMov;

    [SerializeField] private bool walking = false, door1 = false, door2 = false;
    [SerializeField] private bool canMove = true;

    [SerializeField] private GameObject eCanvas, panelBossFight;
    [SerializeField] private SceneTransition sceneTr;

    [SerializeField] private DataControllerSO dataCtrlSO;

    public DataControllerSO DataCtrlSO { get => dataCtrlSO; set => dataCtrlSO = value; }
    public bool CanMove { get => canMove; set => canMove = value; }

    // Start is called before the first frame update
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();

        dataCtrlSO.CurrentPlayerZone = 1;
        transform.position = dataCtrlSO.PlayerPosition;

        canMove = true;
    }

    // Update is called once per frame
    void Update()
    {
        if(canMove)
        {
            Move();
        }
        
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
        x = Input.GetAxisRaw("Horizontal");
        y = Input.GetAxisRaw("Vertical");
        directionMov = new Vector3(x, 0, y);
        rb.velocity = directionMov.normalized * speed;
    }

    void SetAnimantor2()
    {
        if (rb.velocity.magnitude == 0)
        {
            walking = false;
        }
        else
        {
            walking = true;
        }

        animator.SetBool("walking", walking);
        animator.SetFloat("x", x);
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
