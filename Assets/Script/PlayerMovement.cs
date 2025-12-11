using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    Vector2 movement;
    SpriteRenderer sprite;
    Animator anim;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Get input
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        // Walking animation toggle
        bool walking = movement.sqrMagnitude > 0.1f;
        anim.SetBool("isWalking", walking);

        // Sprite flipping
        if (movement.x > 0)
            sprite.flipX = true;   // face RIGHT
        else if (movement.x < 0)
            sprite.flipX = false;  // face LEFT
    }

    void FixedUpdate()
    {
        // Move character
        transform.Translate(movement.normalized * speed * Time.fixedDeltaTime);
    }
}
