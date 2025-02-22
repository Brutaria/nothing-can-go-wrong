using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    [SerializeField]
    public AudioSource AS;
    [SerializeField]
    public List<AudioClip> AC = new List<AudioClip>();

    private IEnumerator MusicPlayer()
    {
        PlayMusic();
        yield return new WaitForSecondsRealtime(120);
        StartCoroutine(MusicPlayer());
    }
    void Start()
    {
        StartCoroutine(MusicPlayer());
    }
    void PlayMusic()
    {
        AS.clip = AC[Random.Range(0,4)];
        AS.Play();
        Debug.Log("Played Music");
    }
}
