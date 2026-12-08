using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallScript : MonoBehaviour
{
    public Vector3 screenPosition;
    public Vector3 worldPosition;
    public Vector3 lookAngle;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("ball button 0 down");
        }
        if (Input.GetMouseButtonDown(1))
        {
            Debug.Log("ball button 1 down");
            //screenPosition = Input.mousePosition;
            //screenPosition.z = Camera.main.nearClipPlane;
            //worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);
            //transform.position = worldPosition;
        }
        //float lookAngle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;
    }
}