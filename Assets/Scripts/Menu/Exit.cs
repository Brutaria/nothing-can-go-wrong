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

    public void QuitToMenu()
    {
        AS.Play();
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}
