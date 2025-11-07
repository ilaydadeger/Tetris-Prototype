using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MenuManager : MonoBehaviour
{
    [SerializeField] private Transform mainMenu, settingMenu;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private Slider musicBackSlider, fxSlider;

    private void Start()
    {
        if (!PlayerPrefs.HasKey("musicVolume"))
        {
            PlayerPrefs.SetFloat("musicVolume", 1);
            musicBackSlider.value=PlayerPrefs.GetFloat("musicVolume");
        }
        else
        {
            musicBackSlider.value=PlayerPrefs.GetFloat("musicVolume");
        }

        fxSlider.value = 1;
    }

    public void SettingsMenuAc()
    {
        mainMenu.GetComponent<RectTransform>().DOLocalMoveX(-1200,.5f);
        settingMenu.GetComponent<RectTransform>().DOLocalMoveX(0,.5f);
    }

    public void SettingMenuKapat()
    {
        mainMenu.GetComponent<RectTransform>().DOLocalMoveX(0,.5f);
        settingMenu.GetComponent<RectTransform>().DOLocalMoveX(1200,.5f);
    }

    public void GamePlay()// bi sonraki sahneye geçmek için
    {
        SceneManager.LoadScene("GamePlay");
    }

    public void BackVolumeDegistir()
    {
        musicSource.volume = musicBackSlider.value;
        PlayerPrefs.SetFloat("musicVolume",musicBackSlider.value);//hafızaya atadık
    }

    public void FXVolumeDegistir()
    {
        PlayerPrefs.SetFloat("FXVolume",fxSlider.value);
    }
}
