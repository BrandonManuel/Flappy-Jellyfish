using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float swimSpeedY;
    public float maxSpeedY;

    private Rigidbody2D rb;
    private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForceY(swimSpeedY, ForceMode2D.Impulse);
            animator.SetBool("isSwimming", true);
        }

        if (rb.linearVelocityY > maxSpeedY)
        {
            rb.linearVelocityY = maxSpeedY;
        }

        if (rb.linearVelocityY <= 0)
        {
            animator.SetBool("isSwimming", false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        print("Collision!");
    }
}
