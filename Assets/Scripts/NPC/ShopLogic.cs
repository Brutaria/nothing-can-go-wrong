using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ShopLogic : MonoBehaviour
{
    private GameObject _shopText;
    public bool isPlayerInTrigger=false;
    public bool isShopOpen=false;
    private GameObject _ShopUI;
    bool opened=false;

    void Start()
    {
        _ShopUI = GameObject.Find("ShopUI");
        _ShopUI.SetActive(false);
        _shopText = GameObject.Find("ShopOpenTextUI");
        _shopText.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if(opened==false)
                _shopText.SetActive(true);
            isPlayerInTrigger=true;
        }
    }

    void Update()
    {
        if(isPlayerInTrigger && Input.GetKeyDown(KeyCode.E))
        {
            opened=true;
            isShopOpen=!isShopOpen;
            Debug.Log("Shop Opened");
            _ShopUI.SetActive(isShopOpen);
            if(isShopOpen){
                _shopText.SetActive(false);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isShopOpen=false;
            isPlayerInTrigger=false;
            _ShopUI.SetActive(false);
            _shopText.SetActive(false);
        }
    }

    public void BootsBuy(){
        Debug.Log("Boots buy action");
    }

    public void HeartBuy(){
        Debug.Log("Heart buy action");
    }

    public void PowederBuy(){
        Debug.Log("Gunpowder buy action");
    }

    public void PepperBuy(){
        Debug.Log("Chilly Pepper buy action");
    }

    public void PotionBuy(){
        Debug.Log("Potion buy action");
    }

    public void ClassBuy(){
        Debug.Log("Class buy action");
    }
}
