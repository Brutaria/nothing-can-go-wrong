using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KillAll : MonoBehaviour
{
    public bool Enable = false;
    void KillEverything()
    {
        GameObject[] Enemies = GameObject.FindGameObjectsWithTag("Enemies");
        foreach(GameObject Enemy in Enemies)
            Destroy(Enemy);
        Destroy(GameObject.FindWithTag("Player"));
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.K) && Enable){
            KillEverything();
        }
    }
}
