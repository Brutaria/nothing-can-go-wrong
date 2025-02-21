using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageToHeal : MonoBehaviour
{
    public bool Enable;
    private Effects efect;
    void Start()
    {
        efect = GetComponent<Effects>();
    }

    private IEnumerator HealCorutine()
    {
        yield return new WaitForSecondsRealtime(5);
        efect.ApplyHeal(5,1,1);
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.H) && Enable)
        {
            efect.ApplyDamage(10);
            StartCoroutine(HealCorutine());
        }
    }
}
