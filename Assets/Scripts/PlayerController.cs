using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Cinemachine.CinemachineImpulseManager.ImpulseEvent;

public class PlayerController : MonoBehaviour
{
    public float velocidad;
    public Rigidbody rb;
    public SpriteRenderer sr;
    public Animator animator;
    
    // Start is called before the first frame update
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        Vector3 directionMov = new Vector3(x, 0, y);
        rb.velocity = directionMov.normalized * velocidad;

        SetAnimator(x, y, directionMov);
    }

    void SetAnimator(float x, float y, Vector3 directionMov)
    {
        animator.SetFloat("Horizontal", x);
        animator.SetFloat("Vertical", y);
        animator.SetFloat("Speed", directionMov.sqrMagnitude);
    }
}
