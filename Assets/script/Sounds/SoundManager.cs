using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;// her yerden ulaşmak için

    [SerializeField] private AudioClip[] musicClips;
    [SerializeField] private AudioSource musicSource;


    [SerializeField] private AudioSource[] sesEfektleri;
    [SerializeField] private AudioSource[] vocalClips;
    
    private AudioClip rastgeleMusicClip;
    
    public bool musicCalsinMi = true;
    public bool efektCalsinMi = true;

    public IconAcKapaManager musicIcon;
    public IconAcKapaManager fxIcon;
    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        rastgeleMusicClip = RastgeleClipSec(musicClips);
        BackGroundMusicCal(rastgeleMusicClip);
    }

    public void VocalSesiCikar()
    {
        if (efektCalsinMi)
        {
            AudioSource source = vocalClips[Random.Range(0, vocalClips.Length)];
            source.Stop();
            source.Play();
        }
     
    }
    public void SesEfektiCikar(int hangiSes)
    {
        if (efektCalsinMi && hangiSes<sesEfektleri.Length)
        {
            sesEfektleri[hangiSes].volume=PlayerPrefs.GetFloat("FXVolume");
            sesEfektleri[hangiSes].Stop();
            sesEfektleri[hangiSes].Play();
        }
    }
    
    public AudioClip RastgeleClipSec(AudioClip[] clip)
    {
        AudioClip rastgeleClip = clip[Random.Range(0, clip.Length)];
        return  rastgeleClip;
    }

    public void BackGroundMusicCal(AudioClip musicClip)
    {
        if (!musicClip || !musicSource || !musicCalsinMi)
        {
            return;
        }
        musicSource.volume=PlayerPrefs.GetFloat("musicVolume");
        musicSource.clip = musicClip;
        musicSource.Play();
    }

    private void MusicGuncelle()
    {
        if (musicSource.isPlaying != musicCalsinMi)
        {
            if (musicCalsinMi)
            {
                rastgeleMusicClip = RastgeleClipSec(musicClips);
                BackGroundMusicCal(rastgeleMusicClip);
            }
            else
            {
                musicSource.Stop();
            }
        }
    }

    public void MusicAcKapa()
    {
        musicCalsinMi = !musicCalsinMi;
        MusicGuncelle();
        
        musicIcon.IconAcKapat(musicCalsinMi);
    }

    public void FXAcKapat()
    {
        efektCalsinMi = !efektCalsinMi;
        
        fxIcon.IconAcKapat(efektCalsinMi);
    }
}
