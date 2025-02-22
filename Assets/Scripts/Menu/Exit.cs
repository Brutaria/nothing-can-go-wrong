using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exit : MonoBehaviour
{
    public AudioSource AS;
    public void QuitButtonClicked()
    {
        AS.Play();
        Application.Quit();
    }
}
