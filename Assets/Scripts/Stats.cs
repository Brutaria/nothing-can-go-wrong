using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Stats : MonoBehaviour
{
    
    public float xp=0;
    public float level=1;
    private int _minutes=0;
    private int _seconds=0;
    public float kills=0;
    public float coins=0;
    public float[] coords=new float[2];

    Slider xpbarUI;
    Slider hpbarUI;
    TextMeshProUGUI ltextUI;
    TextMeshProUGUI timerUI;
    TextMeshProUGUI coinsUI;
    TextMeshProUGUI killsUI;
    GameObject Playergo;

    private UpgradeChooser UC;
    public AudioSource AS;
    public AudioClip AC;

    void Start()
    {
        Playergo = GameObject.FindGameObjectWithTag("Player");
        hpbarUI = GameObject.Find("HpBarUI").GetComponent<Slider>();
        xpbarUI = GameObject.Find("XpBarUI").GetComponent<Slider>();
        ltextUI = GameObject.Find("LevelUI").GetComponent<TextMeshProUGUI>();
        timerUI = GameObject.Find("TimerUI").GetComponent<TextMeshProUGUI>();
        coinsUI = GameObject.Find("CoinsUI").GetComponent<TextMeshProUGUI>();
        killsUI = GameObject.Find("KillsUI").GetComponent<TextMeshProUGUI>();
        UC = GameObject.Find("player").GetComponent<UpgradeChooser>();
    }

    void FixedUpdate(){
        coords[0]=Playergo.transform.position.x;
        coords[1]=Playergo.transform.position.y;
        UpdateCoords();
    }

    void Update()
    {
        CaculateTime();
        UpdateTimer();
    }

    public void CaculateTime(){
        _minutes = Mathf.FloorToInt(Time.time/60);
        _seconds = Mathf.FloorToInt(Time.time%60);
    }

    /// UI UPDATE FUNCIONS

    public void UpdateXpBar()
    {
        if(xp>=100){
            xp=0;
            level++;
            UpdateLevel();
            UC.LeveledUp();
        }
        xpbarUI.value = xp;
    }

    public void UpdateHealthBar(float DisplayHP)
    {
        hpbarUI.value = DisplayHP;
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
        AS.clip = AC;
        AS.Play();
        coinsUI.text = ""+coins;
    }

    public void UpdateKills()
    {
        killsUI.text = ""+kills;
    }

    public void UpdateCoords()
    {
        GameObject.Find("CoordsUI").GetComponent<TextMeshProUGUI>().text = "X: "+ Mathf.FloorToInt(coords[0]) +"\nY: "+ Mathf.FloorToInt(coords[1]);
    }
}
