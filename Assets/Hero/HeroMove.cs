using UnityEngine;
using UnityEngine.InputSystem;

public class HeroMove : MonoBehaviour
{
    [SerializeField] private Vector2 move;
    private float speed = 10f;
    private Rigidbody2D rb;
    private SpriteRenderer spriteR;
    private bool moveBlocked;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteR = GetComponent<SpriteRenderer>();
    }

    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        
        rb.MovePosition(rb.position + move * speed * Time.fixedDeltaTime);
    }

    private void Update()
    {
        AlterFace();
    }

   

    private void AlterFace()
    {
        if (move.x > 0.01f)
            spriteR.flipX = false;
        else if (move.x < -0.01f)
            spriteR.flipX = true;
    }
}
