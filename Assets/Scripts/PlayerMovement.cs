using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;
    private Animator animator;
    private Vector3 _velocity = Vector3.zero;
    
    private float _speed;
    public float maxSpeed;
    
    public bool randomSpeed;
    public float minRandSpeed;
    
    public bool accelerationBased;
    public float acceleration;
    public float deceleration;
    
    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        _speed = maxSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        animator.SetBool("moving", _velocity.magnitude > 0.01);
        
        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");
        Vector3 movement = new Vector3(horizontal, vertical, 0);
        
        //Flip player 
        if (horizontal > 0)
        {
            controller.transform.localScale = new Vector3(1, 1, 1);
        }
        else if (horizontal < 0)
        {
            controller.transform.localScale = new Vector3(-1, 1, 1);
        }
        
        if (Math.Abs(_velocity.magnitude)<0.01 && movement.magnitude > 0 && randomSpeed)
        {
            _speed = Random.Range(minRandSpeed, 2 * maxSpeed);
        }
        else if(!randomSpeed)
        {
            _speed = maxSpeed;
        }
        
        if (accelerationBased)
        {
            movement=movement.normalized;
            if (movement.magnitude > 0)
            {
                // Accelerate towards max speed
                _velocity = Vector3.Lerp(_velocity, movement * _speed, acceleration * Time.deltaTime);
            }
            else
            {
                // Decelerate smoothly
                _velocity = Vector3.Lerp(_velocity, Vector3.zero, deceleration * Time.deltaTime);
            }
        }
        else
        {
            _velocity = new Vector3(horizontal, vertical, 0) * _speed;
        }
        
        controller.Move(_velocity*Time.deltaTime);
    }
}
