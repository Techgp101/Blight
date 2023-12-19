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

    private float posX, posY, posZ;

    private float x, y;
    private Vector3 directionMov;

    [SerializeField] private bool walking = false, door1 = false, door2 = false, key1 = false;
    [SerializeField] private int intKey1 = 0;
    [SerializeField] private int zoneIn = 1;
    [SerializeField] private GameObject eCanvas, panelBossFight;
    [SerializeField] private SceneTransition sceneTr;

    // Start is called before the first frame update
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        GetPlayerPrefs();
        transform.position = new Vector3(posX, posY, posZ);
        PlayerPrefs.SetInt("currentZone", 1);
        PlayerPrefs.Save();
    }

    // Update is called once per frame
    void Update()
    {
        if(Time.timeScale > 0)
        {
            Move();
        }

        if(rb.velocity.magnitude == 0)
        {
            walking = false;
        }
        else
        {
            walking = true;
        }

        //SetAnimator(x, y, directionMov);

        SetAnimantor2();

        if(door1)
        {
            if(Input.GetKeyDown(KeyCode.E))
            {
                intKey1 = 1;
                PlayerPrefs.SetInt("currentZone", 2);
                PlayerPrefs.Save();
                SetPlayerPrefs();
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

        if(door2 && intKey1 == 1)
        {
            if(Input.GetKeyDown(KeyCode.E))
            {
                //panelBossFight.SetActive(true);
                //eCanvas.SetActive(false);
                //Time.timeScale = 0f;
                PlayerPrefs.SetInt("currentZone", 3);
                PlayerPrefs.Save();
                SetPlayerPrefs();
                sceneTr.FadeToScene("CombatScene");
            }            
        }
    }

    void Move()
    {
        x = Input.GetAxisRaw("Horizontal");
        y = Input.GetAxisRaw("Vertical");
        directionMov = new Vector3(x, 0, y);
        rb.velocity = directionMov.normalized * speed;
    }

    void SetAnimator(float x, float y, Vector3 directionMov)
    {
       animator.SetFloat("Horizontal", x);
       animator.SetFloat("Vertical", y);
       animator.SetFloat("Speed", directionMov.sqrMagnitude);
    }

    void SetAnimantor2()
    {
        animator.SetBool("walking", walking);
        animator.SetFloat("x", x);
    }

    public void SetPlayerPrefs()
    {
        PlayerPrefs.SetFloat("posX", transform.position.x);
        PlayerPrefs.SetFloat("posY", transform.position.y);
        PlayerPrefs.SetFloat("posZ", transform.position.z);
        PlayerPrefs.SetInt("key1", intKey1);
        PlayerPrefs.Save();
    }

    void GetPlayerPrefs()
    {
        posX = PlayerPrefs.GetFloat("posX");
        posY = PlayerPrefs.GetFloat("posY");
        posZ = PlayerPrefs.GetFloat("posZ");
        intKey1 = PlayerPrefs.GetInt("key1");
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
