using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ShopLogic : MonoBehaviour
{
    public GameObject _shopText;
    public bool isPlayerInTrigger=false;
    public bool isShopOpen=false;
    private GameObject _ShopUI;

    private PlayerMovement _playerMovement;
    private Health _playerHealth;
    private PlayerShooter _playerShooter;
    private Stats _playerStats;
    public AudioSource AS;
    public AudioClip[] AC;
    private UpgradeChooser UC;

    void Start()
    {
        _playerMovement = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
        _playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<Health>();
        _playerShooter = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerShooter>();
        _playerStats = GameObject.FindGameObjectWithTag("Player").GetComponent<Stats>();
        UC = GameObject.FindGameObjectWithTag("Player").GetComponent<UpgradeChooser>();
        
        _ShopUI = GameObject.Find("ShopUI");
        _ShopUI.SetActive(false);
        _shopText.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            _shopText.SetActive(true);
            isPlayerInTrigger=true;
            _playerShooter.enabled=false;
        }
    }

    void Update()
    {
        if(isPlayerInTrigger && Input.GetKeyDown(KeyCode.E))
        {
            AS.clip = AC[2];
            AS.Play();
            isShopOpen=!isShopOpen;
            Debug.Log("Shop Opened");
            _ShopUI.SetActive(isShopOpen);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isShopOpen=false;
            isPlayerInTrigger=false;
            _ShopUI.SetActive(false);
            _playerShooter.enabled=true;
        }
    }

    public void BootsBuy(){
        if(_playerStats.coins>=5){
            _playerStats.coins-=5;
            _playerMovement.maxSpeed+=25;
            AS.clip = AC[0];
            AS.Play();
            GameObject _boots = GameObject.Find("BootButton");
            _playerStats.UpdateCoins();
            _boots.SetActive(false);
        }
        else{
            AS.clip = AC[1];
            AS.Play();
        }
    }

    public void HeartBuy(){
        if(_playerStats.coins>=5){
            _playerStats.coins-=5;
            _playerHealth.maxHealth+=5;
            AS.clip = AC[0];
            AS.Play();
            GameObject _boots = GameObject.Find("HeartButton");
            _playerStats.UpdateCoins();
            _boots.SetActive(false);
        }
        else{
            AS.clip = AC[1];
            AS.Play();
        }
    }

    public void PowederBuy(){
        if(_playerStats.coins>=5){
            _playerStats.coins-=5;
            _playerShooter.EffectDetails.None.Damage+=0.5f;
            AS.clip = AC[0];
            AS.Play();
            GameObject _boots = GameObject.Find("PowderButton");
            _playerStats.UpdateCoins();
            _boots.SetActive(false);
        }
        else{
            AS.clip = AC[1];
            AS.Play();
        }
    }

    public void PepperBuy(){
        if(_playerStats.coins>=5){
            _playerStats.coins-=5;
            _playerShooter.Cooldown-=0.05f;
            if(_playerShooter.Cooldown<0)
                _playerShooter.Cooldown=0;
            AS.clip = AC[0];
            AS.Play();
            GameObject _boots = GameObject.Find("PepperButton");
            _playerStats.UpdateCoins();
            _boots.SetActive(false);
        }
        else{
            AS.clip = AC[1];
            AS.Play();
        }
    }

    public void PotionBuy(){
        if(_playerStats.coins>=5){
            _playerStats.coins-=5;
            _playerHealth.health+=20;
            AS.clip = AC[0];
            AS.Play();
            GameObject _boots = GameObject.Find("PotionButton");
            _playerStats.UpdateCoins();
            _boots.SetActive(false);
        }
        else{
            AS.clip = AC[1];
            AS.Play();
        }
    }

    public void ClassBuy(){
        if(_playerStats.coins>=5){
            _playerStats.coins-=5;
            UC.ChooseClass();
            Debug.Log("Choose Class");
            AS.clip = AC[0];
            AS.Play();
            GameObject _boots = GameObject.Find("ClassButton");
            _playerStats.UpdateCoins();
            _boots.SetActive(false);
        }
        else{
            AS.clip = AC[1];
            AS.Play();
        }
    }
}
