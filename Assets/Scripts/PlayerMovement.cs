using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D _rb;
    private Animator _animator;
    private Vector2 _velocity = Vector2.zero;
    
    private float _speed;
    public float maxSpeed;
    
    public bool randomSpeed;
    public float minRandSpeed;
    public float randSpeedChangeDuration;
    private float lastRandSpeedTime;

    public bool slide;
    public float slideCoefficient;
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
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _speed = maxSpeed;
        lastRandSpeedTime = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        _animator.SetBool("moving", _velocity.magnitude > 0.01);
        
        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");
        Vector2 movement = new Vector2(horizontal, vertical);
        if(movement.magnitude>1)movement=movement.normalized;
        
        //Flip player 
        if (horizontal > 0)
        {
            _rb.transform.localScale = new Vector3(1, 1, 1);
        }
        else if (horizontal < 0)
        {
            _rb.transform.localScale = new Vector3(-1, 1, 1);
        }
        
        if (randomSpeed && Time.time - lastRandSpeedTime > randSpeedChangeDuration)
        {
            lastRandSpeedTime = Time.time;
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
                _velocity = Vector2.Lerp(_velocity, movement * _speed, acceleration.acceleration * Time.deltaTime);
            }
            else
            {
                if (!slide)
                {
                    // Decelerate smoothly
                    _velocity = Vector2.Lerp(_velocity, Vector3.zero, acceleration.deceleration * Time.deltaTime);
                }
            }
        }
        else
        {
            if (!slide)
            {
                _velocity = movement * _speed;
            }
            else
            {
                _velocity = (movement*_speed*Time.deltaTime + _velocity);
                if (_velocity.magnitude > _speed)
                {
                    _velocity = _velocity.normalized * _speed;
                }
            }
        }
        
        _rb.velocity= _velocity * Time.fixedDeltaTime;
    }
}
