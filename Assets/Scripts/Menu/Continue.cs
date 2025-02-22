using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Continue : MonoBehaviour
{
    private MenuController escapeController;
    public AudioSource AS;
    void Start()
    {
        escapeController = GameObject.Find("MenuController").GetComponent<MenuController>();
    }

    public void ContinueGame()
    {
        AS.Play();
        escapeController.ToggleMenu();
    }
}

    
