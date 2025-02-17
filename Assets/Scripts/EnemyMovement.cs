using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    // Start is called before the first frame update
    private CharacterController controller;
    public CharacterController player_controller;
    public float speed;
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        var direction = (player_controller.transform.position - transform.position).normalized * speed;
        controller.Move(direction * Time.deltaTime);
    }

}
