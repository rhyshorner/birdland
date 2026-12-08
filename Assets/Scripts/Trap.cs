using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trap : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerScript>() != null)
        {
            PlayerScript player = collision.GetComponent<PlayerScript>();

            if(player.transform.position.x > transform.position.x)
                player.KnockBack(1);
            else if (player.transform.position.x < transform.position.x)
                player.KnockBack(-1);
            else
                player.KnockBack(0);
        }
    }
}
