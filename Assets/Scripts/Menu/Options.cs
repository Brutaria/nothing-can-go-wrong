using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Options : MonoBehaviour
{
    private MenuController menuController;
    public void Start()
    {
        menuController = GameObject.Find("MenuController").GetComponent<MenuController>();
    }

    public void OptionsButtonClicked()
    {
        menuController.OpenOptionsMenu();
    }
}
