using System.Collections;
using System.Collections.Generic;
using System.Threading;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class FreezeBoard : MonoBehaviour
{
    public bool Enable;
    public GameObject FreezeScreen;
    public float LastFreeze;
    void FreezeGame()
    {
        var FreezeScreenOBJ = Instantiate(FreezeScreen, transform.position, Quaternion.identity);
        Time.timeScale = 0f;
        StartCoroutine(FreezeCorutine(FreezeScreenOBJ));
    }

    private IEnumerator FreezeCorutine(GameObject freeze)
    {
        yield return new WaitForSecondsRealtime(5);
        Time.timeScale = 1f;
        Destroy(freeze);
    }

    void Start()
    {
        LastFreeze = Time.time-45;
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) && Time.time-LastFreeze > 45 && Enable){
            FreezeGame();
            LastFreeze = Time.time;
        }
    }
}
