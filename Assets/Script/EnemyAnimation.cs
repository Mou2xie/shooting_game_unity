using UnityEngine;

public class EnemyAnimation : MonoBehaviour
{
    Animator anim;
    SpriteRenderer sprite;

    Vector3 lastPos;

    void Start()
    {
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();

        lastPos = transform.position;
    }

    void Update()
    {
        // Calculate movement speed manually
        Vector3 displacement = transform.position - lastPos;
        float speed = displacement.magnitude / Time.deltaTime;

        bool walking = speed > 0.05f;
        anim.SetBool("isWalking", walking);

        // Flip sprite if needed
        if (displacement.x > 0.01f) sprite.flipX = false;   // moving right
        if (displacement.x < -0.01f) sprite.flipX = true;   // moving left

        lastPos = transform.position;
    }
}
