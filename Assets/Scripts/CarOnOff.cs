using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.Utility;
using Cinemachine;

public class CarOnOff : MonoBehaviour
{
    public BoxCollider boxCollider;
    public Animator animator;
    public Camera camera;
    public CinemachineVirtualCamera vc;
    public bool isCar = false; 
    public bool mcOnOff = false;
    PlayerCar playerCar;

    private readonly int hashCar = Animator.StringToHash("Car");
    void Start()
    {
        boxCollider = GetComponent<BoxCollider>();
        animator = GetComponent<Animator>();
        camera = Camera.main.GetComponent<Camera>();
        vc = camera.GetComponent<CinemachineVirtualCamera>();
        playerCar = GetComponent<PlayerCar>();
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.E) && isCar)
        {
            playerCar.carOnOff = true;
            mcOnOff = true;
            //animator.SetBool(hashCar, true);
            camera.enabled = true;
        }

        else if (Input.GetKey(KeyCode.F) && isCar)
        {
            playerCar.carOnOff = false;
            mcOnOff = false;
            //animator.SetBool(hashCar, true);
            camera.enabled = false;
        }
    }

    
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("true");
            isCar = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("false");
            isCar = false;
        }
    }





}
