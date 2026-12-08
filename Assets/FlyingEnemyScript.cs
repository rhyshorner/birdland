using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyingEnemyScript : MonoBehaviour
{
    public float chaseSpeed;
    public float runSpeed;
    public float returnSpeed;
    public float chaseCatchDistance;
    public float runCatchDistance;

    public bool chase = false;
    public Transform startingPoint;
    private GameObject player;
    public LogicScript logicScript;

    public bool IsChaser = true; // or runner

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        logicScript = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if(player == null) 
            return;

        if (IsChaser)
        {
            if (chase == true)
                Chase();
            else
                ReturnStartPoint();
        }
        else if (!IsChaser) // is a runner
        {
            if (chase == true)
                Run();
            else
                ReturnStartPoint();
        }

        Flip();
    }

    private void Chase()
    {
        transform.position = Vector2.MoveTowards(transform.position, player.transform.position, chaseSpeed * Time.deltaTime);
        
        //Debug.Log($"chase distance: {Vector2.Distance(transform.position, player.transform.position)}");
        if (Vector2.Distance(transform.position, player.transform.position) <= chaseCatchDistance)
        {
            Debug.Log("bird caught player");
            // change speed or shoot or animation etc
        }
        else
        {
            // reset variables
        }
    }

    private void Run()
    {
        transform.position = Vector2.MoveTowards(transform.position, player.transform.position, -runSpeed * Time.deltaTime);

        //Debug.Log($"run distance: {Vector2.Distance(transform.position, player.transform.position)}");
        if (Vector2.Distance(transform.position, player.transform.position) <= runCatchDistance)
        {
            Destroy(gameObject);
            Debug.Log("Player caught bird");
            logicScript.AddBirdToScore();
            // change speed or shoot or animation etc
        }
        else
        {
            // reset variables
        }
    }

    private void ReturnStartPoint()
    {
        transform.position = Vector2.MoveTowards(transform.position, startingPoint.position, returnSpeed * Time.deltaTime);
    }

    private void Flip()
    {
        if (IsChaser)
        {
            if (transform.position.x > player.transform.position.x)
                transform.rotation = Quaternion.Euler(0, 0, 0);
            else
                transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        else if (!IsChaser)
        {
            if (transform.position.x > player.transform.position.x)
                transform.rotation = Quaternion.Euler(0, 180, 0);
            else
                transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }


}
