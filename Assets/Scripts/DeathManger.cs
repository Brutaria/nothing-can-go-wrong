using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DeathManger : MonoBehaviour
{
    private GameObject endScreen;
    // Start is called before the first frame update
    void Start()
    {
        endScreen = GameObject.Find("death_screen");
        endScreen.SetActive(false);
    }

    public void Die(int coins,int kills,int minutes, int seconds)
    {
        Time.timeScale = 0;
        var image = endScreen.transform.Find("Image");
        image.Find("nr_coin").GetComponent<TextMeshProUGUI>().text = "" + coins;
        image.Find("nr_kills").GetComponent<TextMeshProUGUI>().text = "" + kills;
        image.Find("time").GetComponent<TextMeshProUGUI>().text = "" + minutes + ":"+ seconds;
        
        endScreen.SetActive(true);
    }
}
