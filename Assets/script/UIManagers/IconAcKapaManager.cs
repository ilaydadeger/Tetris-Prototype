using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IconAcKapaManager : MonoBehaviour
{
    public Sprite acikIcon;
    public Sprite kapaliIkon;
    
    private Image iconImg;

    public bool varsayilanIconDurumu = true;

    private void Start()
    {
        iconImg= GetComponent<Image>();
        
        iconImg.sprite=(varsayilanIconDurumu) ? acikIcon : kapaliIkon; //aşağıdaki satırın aynısı
/*
        if (varsayilanIconDurumu == true)
        {
            iconImg.sprite = acikIcon;
        }
        else
        {
            iconImg.sprite = kapaliIkon;
        } */
    }

    public void IconAcKapat(bool iconDurumu)
    {
        if (!iconImg || !acikIcon || !kapaliIkon)
        {
            return;
        }
        iconImg.sprite = (iconDurumu) ? acikIcon : kapaliIkon;
    }
}
