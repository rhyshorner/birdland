using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    private Rigidbody2D Rb;
    private Animator anim;

    public int fruitScore;

    [Header("Move info")]
    public float moveSpeed = 12;
    public float jumpForce = 20;
    public Vector2 wallJumpDirection = new Vector2(8, 18);
    public float wallSlidingSpeed = 0.05f;

    private bool canDoubleJump;
    private float movingInput;
    private bool facingRight = true;
    private int facingDirection = 1;

    [Header("Collision info")]
    public LayerMask whatIsGround;

    public float groundCheckDistanceDown;
    public float groundCheckDistanceLeftAngle;
    public float groundCheckDistanceRightAngle;

    public float wallCheckDistance;
    private bool isGrounded;
    private bool isWallDetected;
    private bool canWallSlide;
    private bool isWallSliding;
    private bool canMove;

    public LogicScript LogicScript;

    [Header("knockback info")]
    [SerializeField] private Vector2 knockbackDirection;
    private bool isKnocked;
    [SerializeField] private float knockbackTime;
    private bool canBeKnocked = true;
    [SerializeField] private float knockbackProtectionTime;

    [Header("Mouse clicks and ball stuff")]
    public Vector3 screenPosition;
    public Vector3 worldPosition;
    public GameObject ball;

    // Start is called before the first frame update
    void Start()
    { 
        Rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        // this is the same as dragging and dropping a gameObject into the property reference in editor ui
        LogicScript = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Player button 0 down");
            _SpawnBall();
        }

        AnimationControllers();

        if (isKnocked)
            return;

        FlipController();
        CollisionChecks();
        InputChecks();

        if (isGrounded)
        {
            canDoubleJump = true;
            canMove = true;
        }
            

        if(canWallSlide) 
        { 
            isWallSliding = true;
            Rb.velocity = new Vector2(Rb.velocity.x, Rb.velocity.y * 0.4f);
        }

        Move();
    }

    private void AnimationControllers()
    {
        bool isMoving = Rb.velocity.x != 0;
        anim.SetBool("isMoving", isMoving);
        anim.SetBool("isKnocked", isKnocked);
    }

    private void InputChecks()
    {
        movingInput = Input.GetAxis("Horizontal");

        if (Input.GetAxis("Vertical") < 0)
            canWallSlide = false;

        if (Input.GetKeyDown(KeyCode.Space))
            JumpButton();
    }

    private void JumpButton()
    {
        if(isWallSliding)
        {
            WallJump();
        }
        else if (isGrounded)
        {
            Jump();
        } 
        else if (canDoubleJump)
        {
            canDoubleJump = false;
            Jump();
        }
        canWallSlide = false;
    }

    public void KnockBack(Transform damageTransform)
    {
        isKnocked = true;
        if (!canBeKnocked)
            return;

        AddFruitToScore(-1);
        GetComponent<CameraShakeFX>().ScreenShake(-facingDirection);
        Rb.velocity = new Vector2(knockbackDirection.x, knockbackDirection.y);

        Invoke("CancelKnockback", knockbackTime);
        Invoke("AllowKnockbank", knockbackProtectionTime);
    }
    public void KnockBack(int direction)
    {
        isKnocked = true;
        if (!canBeKnocked)
            return;

        AddFruitToScore(-1);
        GetComponent<CameraShakeFX>().ScreenShake(-facingDirection);
        Rb.velocity = new Vector2(knockbackDirection.x * direction, knockbackDirection.y);

        Invoke("CancelKnockback", knockbackTime);
        Invoke("AllowKnockbank", knockbackProtectionTime);
    }

    [ContextMenu("Increase Score")]
    public void AddFruitToScore(int howManyToAdd)
    {
        LogicScript.playersFruits = LogicScript.playersFruits + howManyToAdd;
        if (LogicScript.playersFruits < 0)
        {
            LogicScript.playersFruits = 0;
            // Destroy(gameObject); // uncomment this for dieing
        }

        LogicScript.UpdateScore();
    }

    private void CancelKnockback()
    {
        isKnocked = false;
    }
    private void AllowKnockbank()
    {
        canBeKnocked = true;
    }

    private void Move()
    {
        if(canMove)
            Rb.velocity = new Vector2(moveSpeed * movingInput, Rb.velocity.y);
    }

    private void Jump()
    {
        Rb.velocity = new Vector2(Rb.velocity.x, jumpForce);
    }

    private void WallJump()
    {
        canDoubleJump = true;
        canMove = false;
        Rb.velocity = new Vector2(wallJumpDirection.x * -facingDirection, wallJumpDirection.y);
        Debug.Log($"wall jumpfeddddd, {Rb.velocity}");
    }

    private void FlipController()
    {
        if(facingRight && Rb.velocity.x < - 0.5f)
            Flip();
        else if(!facingRight && Rb.velocity.x > 0.5f)
            Flip();
    }
    private void Flip()
    {
        facingDirection = facingDirection * -1;
        facingRight = !facingRight;
        transform.Rotate(0, 180, 0);
    }

    private void CollisionChecks()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistanceDown, whatIsGround);
        if(!isGrounded)
            isGrounded = Physics2D.Raycast(transform.position, new Vector2(transform.position.x - groundCheckDistanceLeftAngle, transform.position.y - groundCheckDistanceDown), groundCheckDistanceDown, whatIsGround);
        if(!isGrounded)
            isGrounded = Physics2D.Raycast(transform.position, new Vector2(transform.position.x + groundCheckDistanceRightAngle, transform.position.y - groundCheckDistanceDown), groundCheckDistanceDown, whatIsGround);

        isWallDetected = Physics2D.Raycast(transform.position, Vector2.right * facingDirection, wallCheckDistance, whatIsGround);

        if(isWallDetected && Rb.velocity.y < 0.3)
            canWallSlide = true;
            

        if (!isWallDetected)
        {
            isWallSliding = false;
            canWallSlide = false;
        }
    }

    private void _SpawnBall()
    {
        screenPosition = Input.mousePosition;
        screenPosition.z = Camera.main.nearClipPlane;
        worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);
        //transform.position = worldPosition;

        Instantiate(ball, worldPosition, transform.rotation);
    }

    private void OnDrawGizmos()
    {
        Vector2 test = new Vector2(transform.position.x - groundCheckDistanceLeftAngle, transform.position.y - groundCheckDistanceDown);
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x, transform.position.y - groundCheckDistanceDown));
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x - groundCheckDistanceLeftAngle, transform.position.y - groundCheckDistanceDown));
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x + groundCheckDistanceRightAngle, transform.position.y - groundCheckDistanceDown));
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x +wallCheckDistance * facingDirection, transform.position.y));
    }
}




/* gets the mouse position when left click
        if (Input.GetButtonDown("Fire1"))
            Debug.Log(Input.mousePosition);
*/