using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    protected Animator anim;
    protected Rigidbody2D rb;
    [SerializeField] protected int facingDirection = -1;
    [SerializeField] protected LayerMask whatIsGround;

    [SerializeField] protected float groundCheckDistanceDown;
    [SerializeField] protected float groundCheckDistanceDownAngle;
    [SerializeField] protected int ledgeDistance;
    [SerializeField] protected float wallCheckDistance;

    [SerializeField] protected bool wallDetected;
    [SerializeField] protected bool groundDetected;
    [SerializeField] protected bool ledgeDetected;

    protected virtual void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void Damage()
    {
        Debug.Log("I was damaged");
        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.GetComponent<PlayerScript>() != null)
        {
            PlayerScript player = collision.collider.GetComponent<PlayerScript>();
            player.KnockBack(transform);
        }
    }

    protected virtual void Flip()
    {
        facingDirection = facingDirection * -1;
        transform.Rotate(0, 180, 0);
    }

    protected virtual void CollisionChecks()
    {
        groundDetected = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistanceDown, whatIsGround);

        ledgeDetected = !Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y + 2), -transform.right - transform.up, ledgeDistance, whatIsGround);
        wallDetected = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y), Vector2.right * facingDirection, wallCheckDistance, whatIsGround);
    }

    protected virtual void OnDrawGizmos()
    {
        // ground
        Gizmos.DrawLine(transform.position, new Vector2(transform.position.x, transform.position.y - groundCheckDistanceDown));

        // ledge
        Gizmos.DrawLine(new Vector2(transform.position.x, transform.position.y + 2), new Vector2((transform.position.x + ledgeDistance), transform.position.y - groundCheckDistanceDownAngle));

        // wall
        Gizmos.DrawLine(transform.position, new Vector2(transform.position.x + wallCheckDistance * facingDirection, transform.position.y));
    }
}
