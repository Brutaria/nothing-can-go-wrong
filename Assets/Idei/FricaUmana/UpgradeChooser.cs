using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class UpgradeChooser : MonoBehaviour
{
    public GameObject Upgrader;
    private GameObject PrevUpgrader;
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.P))
        {
            LeveledUp();
        }
    }
    void LeveledUp()
    {
        GameObject UpgradeChooserOBJ = Instantiate(Upgrader, transform.position, Quaternion.identity);
        //Click pe upgrade
        PrevUpgrader = Upgrader;
        Upgrader = UpgradeChooserOBJ;
        if(PrevUpgrader != null)
        {
            Destroy(PrevUpgrader);
        }
    }
}
