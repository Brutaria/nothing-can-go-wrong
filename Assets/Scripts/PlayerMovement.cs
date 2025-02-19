using System;
using System.Collections;
using System.Collections.Generic;
using NothingCanGoWrong.Extensions;
using UnityEngine;
using Random = UnityEngine.Random;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController _controller;
    private Animator _animator;
    private Vector3 _velocity = Vector3.zero;
    
    private float _speed;
    public float maxSpeed;
    
    public bool randomSpeed;
    public float minRandSpeed;
    [Serializable]
    public class AccelerationDetails
    {
        public bool enable;
        public float acceleration;
        public float deceleration;
    };
    public AccelerationDetails acceleration;

    // Start is called before the first frame update
    void Start()
    {
        _controller = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();
        _speed = maxSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        _animator.SetBool("moving", _velocity.magnitude > 0.01);
        
        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");
        Vector2 movement = new Vector3(horizontal, vertical);
        if(movement.magnitude>1)movement=movement.normalized;
        
        //Flip player 
        if (horizontal > 0)
        {
            _controller.transform.localScale = new Vector3(1, 1, 1);
        }
        else if (horizontal < 0)
        {
            _controller.transform.localScale = new Vector3(-1, 1, 1);
        }
        
        if (Math.Abs(_velocity.magnitude)<0.01 && movement.magnitude > 0 && randomSpeed)
        {
            _speed = Random.Range(minRandSpeed, 2 * maxSpeed);
        }
        else if(!randomSpeed)
        {
            _speed = maxSpeed;
        }
        
        if (acceleration.enable)
        {
            if (movement.magnitude > 0)
            {
                // Accelerate towards max speed
                _velocity = Vector3.Lerp(_velocity, movement * _speed, acceleration.acceleration * Time.deltaTime);
            }
            else
            {
                // Decelerate smoothly
                _velocity = Vector3.Lerp(_velocity, Vector3.zero, acceleration.deceleration * Time.deltaTime);
            }
        }
        else
        {
            _velocity = movement * _speed;
        }
        
        _controller.Move(_velocity*Time.deltaTime);
        transform.position = transform.position.ToVector2();
    }
}
