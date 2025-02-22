using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Options : MonoBehaviour
{
    private MenuController menuController;
    public AudioSource AS;
    public void Start()
    {
        menuController = GameObject.Find("MenuController").GetComponent<MenuController>();
    }

    public void OptionsButtonClicked()
    {
        AS.Play();
        menuController.OpenOptionsMenu();
    }
}
