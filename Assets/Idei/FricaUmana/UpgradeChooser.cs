using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.Rendering;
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
        PrevUpgrader = Upgrader;
        Upgrader = UpgradeChooserOBJ;
        Upgrader.SetActive(true);
        if(PrevUpgrader != null)
        {
            Destroy(PrevUpgrader);
        }
    }

    public void ChosedCard()
    {
        Upgrader.SetActive(false);
    }
}
