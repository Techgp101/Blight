using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Cinemachine.CinemachineImpulseManager.ImpulseEvent;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private  Rigidbody rb;
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private Animator animator;

    private float x, y;
    private Vector3 directionMov;
    
    // Start is called before the first frame update
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        Move();

        SetAnimator(x, y, directionMov);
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
}
