using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 2;
    public float jumpSpeed = 3;
    public Rigidbody2D rbody2D;
    private InputAction moveAction;
    public Vector2 moveDirection;
    public SpriteRenderer spriteRenderer;

    void Awake()
    {
        rbody2D = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions["Move"];
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    void Start()
    {
        
    }

    void FixedUpdate()
    {
        moveDirection = moveAction.ReadValue<Vector2>();
        rbody2D.linearVelocity = new Vector2(moveDirection.x * moveSpeed, rbody2D.linearVelocity.y);

        if(moveDirection.x > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if(moveDirection.x < 0)
        {
            spriteRenderer.flipX = true;
        }
    }
}
