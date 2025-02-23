using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

[Serializable]
public enum MenuType
{
    MainMenu,
    Gameplay,
}
public class MenuController : MonoBehaviour
{
    // Start is called before the first frame update
    private GameObject menu;
    private GameObject optionsMenu;
    private PlayerMovement playerMovement;
    private PlayerShooter playerShooter;
    private Health playerHealth;
    private TextMeshProUGUI hpCounter;
    private TextMeshProUGUI speedCounter;
    private TextMeshProUGUI damageCounter;
    private TextMeshProUGUI attackspeedCounter;

    public MenuType menuType;
    void Start()
    {
        if (menuType == MenuType.Gameplay)
        {
            playerMovement = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
            playerShooter = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerShooter>();
            playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<Health>();
            menu = gameObject.transform.parent.Find("Menu").gameObject;
            hpCounter = menu.transform.Find("Image").Find("hp_val").GetComponent<TextMeshProUGUI>();
            speedCounter = menu.transform.Find("Image").Find("ms_val").GetComponent<TextMeshProUGUI>();
            damageCounter = menu.transform.Find("Image").Find("str_val").GetComponent<TextMeshProUGUI>();
            attackspeedCounter = menu.transform.Find("Image").Find("as_val").GetComponent<TextMeshProUGUI>();
            menu.SetActive(false);

        }
        optionsMenu = GameObject.Find("OptionsMenu");
        optionsMenu.SetActive(false);
    }

    public void ToggleMenu()
    {
        menu.SetActive(!menu.activeSelf);
        optionsMenu.SetActive(false);
        playerShooter.enabled = !playerShooter.enabled;
        playerMovement.enabled = !playerMovement.enabled;
    }

    public void OpenOptionsMenu()
    {
        optionsMenu.SetActive(true);
    }
    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (menuType == MenuType.Gameplay)
            {
                ToggleMenu();
            }
            else
            {
                optionsMenu.SetActive(false);
            }
        }

        if (menuType == MenuType.Gameplay && menu.activeSelf)
        {
            Debug.Log(playerHealth.health);
            hpCounter.text = $"{(int)playerHealth.health}/{(int)playerHealth.maxHealth}";
            speedCounter.text = $"{playerMovement.GetSpeed()}";
            damageCounter.text = $"{playerShooter.EffectDetails.None.Damage}";
            attackspeedCounter.text = $"{playerShooter.Cooldown}";
        }
    }
}
