using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//1. WheelCollider 바닥 마찰로 이동 2. WheelModels 모델링은 콜라이더와 같이 회전 하기 위해

public class PlayerCar : MonoBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider fL_c;
    public WheelCollider fR_c;
    public WheelCollider bL_c;
    public WheelCollider bR_c;

    [Header("Wheel Models")]
    public Transform fL_m;
    public Transform fR_m;
    public Transform bL_m;
    public Transform bR_m;

    [Header("CarSetting")]
    public Vector3 centerOfMass = new Vector3(0f, -0.5f, 0f); 
    public float maxSteerAngle = 35f;  
    public float maxMotorTorque = 2500f; 
    public float maxbrakeTorque = 3500f; 
    public float maxSpeed = 3000f; 
    public float emergencyBrakeForce = 50000f; 

    [Header("Car current Speed")]
    public float currentSpeed = 0f;
    private float SteerInput = 0f;
    private float forward = 0f;
    private float back = 0f; 
    private bool reverse = false; 
    private float motorInput = 0f; 
    private float brake = 0f; 
    public bool isEmergencyBraking = false; 

    public Rigidbody rb;

    public bool carOnOff = false;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
            rb.centerOfMass = centerOfMass;
        carOnOff = false;
    }


    void FixedUpdate()
    {
       

        #region 바퀴 회전 x축 회전

        #endregion

        HandleMotor();
        HandleSteering();

    }

    private void HandleSteering()
    {
        float steerAngle = maxSteerAngle * SteerInput;
        fL_c.steerAngle = steerAngle;
        fR_c.steerAngle = steerAngle;
    }

    void HandleMotor()
    {
        if (isEmergencyBraking)
        {
            fL_c.motorTorque = 0; 
            fR_c.motorTorque = 0; 
            bL_c.motorTorque = 0; 
            bR_c.motorTorque = 0; 

            fL_c.brakeTorque = emergencyBrakeForce; 
            fR_c.brakeTorque = emergencyBrakeForce; 
            bL_c.brakeTorque = emergencyBrakeForce;
            bR_c.brakeTorque = emergencyBrakeForce;

        }
        else 
        {
            fL_c.motorTorque = maxMotorTorque * motorInput;
            fR_c.motorTorque = maxMotorTorque * motorInput;
            bL_c.motorTorque = maxMotorTorque * motorInput;
            bR_c.motorTorque = maxMotorTorque * motorInput;

            fL_c.brakeTorque = 0;
            fR_c.brakeTorque = 0;
            bL_c.brakeTorque = 0;
            bR_c.brakeTorque = 0;
        }
    }

    private void Update()
    {
        if (carOnOff)
        {
            SteerInput = Input.GetAxis("Horizontal");
            motorInput = Input.GetAxis("Vertical");
            isEmergencyBraking = Input.GetKey(KeyCode.B);
            currentSpeed = rb.velocity.magnitude * 3.6f;
        }
        
    }

    private void LateUpdate()
    {
        UpdateWheelModel(fL_c, fL_m); 
        UpdateWheelModel(fR_c, fR_m); 
        UpdateWheelModel(bL_c, bL_m); 
        UpdateWheelModel(bR_c, bR_m); 
    }
    void UpdateWheelModel(WheelCollider collider, Transform model)
    {
        Vector3 pos;
        Quaternion rot;
        collider.GetWorldPose(out pos, out rot); 
        model.position = pos; 
        model.rotation = rot; 

    }

}
