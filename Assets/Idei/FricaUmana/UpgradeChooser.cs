using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.Rendering;
using UnityEngine;

public class UpgradeChooser : MonoBehaviour
{
    public GameObject Upgrader;
    public GameObject Classer;
    private GameObject PrevUpgrader;
    private GameObject ClassChooserOBJ;
    public GameObject Camera;
    public void LeveledUp()
    {
        GameObject UpgradeChooserOBJ = Instantiate(Upgrader, new Vector3 (Camera.transform.position.x, Camera.transform.position.y, 0), Quaternion.identity);
        PrevUpgrader = Upgrader;
        Upgrader = UpgradeChooserOBJ;
        Upgrader.SetActive(true);
        if(PrevUpgrader != null)
        {
            Destroy(PrevUpgrader);
        }
        Time.timeScale = 0;
    }

    public void ChosedCard()
    {
        Upgrader.SetActive(false);
        Time.timeScale = 1;
    }

    public void ChooseClass()
    {
        ClassChooserOBJ = Instantiate(Classer, transform.position, Quaternion.identity);
        Time.timeScale = 0;
    }

    public void ChosedClass()
    {
        Time.timeScale = 1;
        Destroy(ClassChooserOBJ);
    }
}
