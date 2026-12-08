using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Fox : Enemy
{
    [SerializeField] private float speed;


    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    void Update()
    {
        rb.velocity = new Vector2(speed * facingDirection, rb.velocity.y);
        CollisionChecks();

        if (wallDetected)// || ledgeDetected)
            Flip();
    }
}
