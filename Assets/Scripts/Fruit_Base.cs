using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fruit_Base : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerScript>() != null)
        {
            collision.GetComponent<PlayerScript>().AddFruitToScore(1);
            Destroy(gameObject);
        }
    }
}
