using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Stats : MonoBehaviour
{
    public float health;
    public float maxHealth;
    public float xp=0;
    public bool immune = false;
    public float level=1;
    private int _minutes=0;
    private int _seconds=0;
    public float kills=0;
    public float coins=0;

    Slider xpbarUI;
    TextMeshProUGUI ltextUI;
    TextMeshProUGUI timerUI;
    TextMeshProUGUI coinsUI;
    TextMeshProUGUI killsUI;

    void Start()
    {
        xpbarUI = GameObject.Find("XpBarUI").GetComponent<Slider>();
        ltextUI = GameObject.Find("LevelUI").GetComponent<TextMeshProUGUI>();
        timerUI = GameObject.Find("TimerUI").GetComponent<TextMeshProUGUI>();
        coinsUI = GameObject.Find("CoinsUI").GetComponent<TextMeshProUGUI>();
        killsUI = GameObject.Find("KillsUI").GetComponent<TextMeshProUGUI>();

        health = maxHealth;
    }

    void Update()
    {
        CaculateTime();
        UpdateTimer();
    }

    void FixedUpdate()
    {
        /// THIS IS INNEFICIENT, CALL UPDATE ONLY WHEN DATA CHANGES
        //UpdateCoins();
        //UpdateKills();
        //UpdateLevel();
        //UpdateTimer();
        //UpdateXpBar();
    }

    public void Damage(float damage)
    {
        if (immune)
        {
            return;
        }
        health -= damage;
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void Heal(float heal)
    {
        if(health + heal <= maxHealth)
            health += heal;
    }

    public void CaculateTime(){
        _minutes = Mathf.FloorToInt(Time.time/60);
        _seconds = Mathf.FloorToInt(Time.time%60);
    }

    /// UI UPDATE FUNCIONS

    public void UpdateXpBar()
    {
        xpbarUI.value = xp / 100;
    }

    public void UpdateLevel()
    {
        ltextUI.text = "LV " + level;
    }

    public void UpdateTimer()
    {
        timerUI.text = $"{_minutes:D2}:{_seconds:D2}";
    }

    public void UpdateCoins()
    {
        coinsUI.text = ""+coins;
    }

    public void UpdateKills()
    {
        killsUI.text = ""+kills;
    }
}
