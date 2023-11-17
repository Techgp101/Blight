using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMap : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private bool snowWT;
    private Rigidbody rb;
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
        GoSnowWorld();
    }

    void Movement()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        Vector3 directionMov = new Vector3(x, 0, y);
        rb.velocity = directionMov.normalized * speed;
    }

    void GoSnowWorld()
    {
        if(snowWT)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                SceneManager.LoadScene("CombatScene");
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SnowTrigger"))
        {
            snowWT = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("SnowTrigger"))
        {
            snowWT = false;
        }
    }
}
