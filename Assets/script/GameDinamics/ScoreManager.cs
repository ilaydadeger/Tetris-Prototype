using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class ScoreManager : MonoBehaviour
{
    private int skor = 0;
    private int satirlar;
    public int level = 1;

    public int seviyedekiSatirSayisi = 5;

    private int minSatir = 1;
    private int maxSatir = 4;
    
    public TextMeshProUGUI satirText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI skorText;

    public bool levelGecildiMi=false;


    private void Start()
    {
        ResetFonk();
    }
    public void ResetFonk()
    {
        level = 1;
        satirlar = seviyedekiSatirSayisi * level;
        TextGuncelleFonk();
    }
    public void SatirSkoru(int n)
    {
        levelGecildiMi = false;
        n = Mathf.Clamp(n,minSatir,maxSatir);

        switch (n)
        {
            case 1:
                skor += 30 * level;
                break;
            case 2:
                skor += 50 * level;
                break;
            case 3:
                skor += 150 * level;
                break;
            case 4:
                skor += 500 * level;
                break;
        }

        satirlar -= n;
        if (satirlar <= 0)
        {
            LevelAtla();
        }
        TextGuncelleFonk();
    }

    void TextGuncelleFonk()
    {
        if (skorText)
        {
            skorText.text = BasaSifirEkle(skor, 5);
        }

        if (levelText)
        {
            levelText.text = level.ToString();
        }

        if (satirText)
        {
            satirText.text = satirlar.ToString();
        }
    }

    string BasaSifirEkle(int skor, int rakamSayisi)
    {
        string skorString = skor.ToString();

        while (skorString.Length < rakamSayisi)
        {
            skorString = "0" + skorString;
        }
        return skorString;
    }

    public void LevelAtla()
    {
        level++;
        satirlar = seviyedekiSatirSayisi * level;
        levelGecildiMi = true;
    }

    







}
