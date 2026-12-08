using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrivingScript : MonoBehaviour
{

    public WheelJoint2D wheelFront;
    public WheelJoint2D wheelBack;

    private JointMotor2D backMotor;
    private JointMotor2D forwardMotor;

    public float forwardSpeed;
    public float backwardSpeed;
    public float torque;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float x = Input.GetAxis("Horizontal");

        if(x > 0)
        {
            backMotor.motorSpeed = forwardSpeed;
            forwardMotor.motorSpeed = forwardSpeed;

            backMotor.maxMotorTorque = torque;
            forwardMotor.maxMotorTorque = torque;

            wheelFront.motor = forwardMotor;
            wheelBack.motor = backMotor;
        }

        else if(x < 0)
        {
            backMotor.motorSpeed = backwardSpeed;
            forwardMotor.motorSpeed = backwardSpeed;

            backMotor.maxMotorTorque = torque;
            forwardMotor.maxMotorTorque = torque;

            wheelFront.motor = forwardMotor;
            wheelBack.motor = backMotor;
        }
        else
        {
            backMotor.motorSpeed = 0;
            forwardMotor.motorSpeed = 0;

            backMotor.maxMotorTorque = torque;
            forwardMotor.maxMotorTorque = torque;

            wheelFront.motor = forwardMotor;
            wheelBack.motor = backMotor;
        }
    }
}
