using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    Animator anim;
    Rigidbody2D rb;
    SpriteRenderer sr;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Animation state
        bool walking = rb.linearVelocity.magnitude > 0.1f;
        anim.SetBool("isWalking", walking);

        // Flip direction
        if (rb.linearVelocity.x > 0.1f) sr.flipX = false;
        else if (rb.linearVelocity.x < -0.1f) sr.flipX = true;
    }
}
