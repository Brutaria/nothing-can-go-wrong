using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class UpgradeChooser : MonoBehaviour
{
    public GameObject Upgrader;
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.P))
        {
            LeveledUp();
        }
    }
    void LeveledUp()
    {
        var UpgradeChooserOBJ = Instantiate(Upgrader, transform.position, Quaternion.identity);
        //Click pe upgrade
        //Destroy(UpgradeChooserOBJ);
    }
}
