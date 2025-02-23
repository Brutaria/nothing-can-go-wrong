using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pickup : MonoBehaviour
{
    private AudioSource AS;
    void Start()
    {
        AS = GameObject.Find("player").GetComponents<AudioSource>()[4];
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            AS.Play();
            Stats playerStats = other.gameObject.GetComponent<Stats>();
            playerStats.coins += 1;
            playerStats.UpdateCoins();
            Destroy(gameObject);
        }
    }

}
