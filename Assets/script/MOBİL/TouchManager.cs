using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class TouchManager : MonoBehaviour
{//delegate , içinde fonksiyonlar barındırır.
    //delegate tanımladık
   public delegate void DokunmaEventDelegate( Vector2 swipePos);
    //delegate objesi oluşturduk
    public static event DokunmaEventDelegate SwipeEvent;

    private Vector2 dokunmaHareketi;
    public int minSuruklemeUzaklik = 20;

    [SerializeField] private TextMeshProUGUI taniTxt_1, taniTxt_2;
    public bool taniKullanilsinMi = false;

    private void Start()
    {
        TaniYazdir("","");
    }


    void Surukle()
    {
        if (SwipeEvent != null)
        {
            SwipeEvent(dokunmaHareketi );
        }
    }

    void TaniYazdir(string txt_1, string txt_2)
    {
        taniTxt_1.gameObject.SetActive(taniKullanilsinMi);
        taniTxt_2.gameObject.SetActive(taniKullanilsinMi);

        if (taniTxt_1 && taniTxt_2)
        {
            taniTxt_1.text = txt_1;
            taniTxt_2.text = txt_2;
        }
    }

    string SuruklemeTani(Vector2 suruklemeHareket)
    {
        string direction = "";
        if (Mathf.Abs(suruklemeHareket.x) > Mathf.Abs(suruklemeHareket.y))
        {
            direction=(suruklemeHareket.x >= 0) ? "sag" : "sol";
        }
        else
        {
            direction = (suruklemeHareket.y >= 0) ? "yukari" : "asagi";
        }
        return direction;
    }

    private void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.touches[0];
            if (touch.phase == TouchPhase.Began)
            {
                dokunmaHareketi = Vector2.zero;
                TaniYazdir("","");
            } else if (touch.phase==TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
            {
                dokunmaHareketi += touch.deltaPosition;
                if (dokunmaHareketi.magnitude > minSuruklemeUzaklik)
                {
                    Surukle();
                    TaniYazdir("Sürükleme kontrolü",dokunmaHareketi.ToString()+" "+SuruklemeTani(dokunmaHareketi));
                }
            }
        }
    }
}
