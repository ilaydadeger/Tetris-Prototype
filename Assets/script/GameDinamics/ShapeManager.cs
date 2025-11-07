using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShapeManager : MonoBehaviour
{
    [SerializeField] private bool donebilirmi = true;
    [SerializeField]
    private string sortingLayerName = "sekiller";

    public Sprite shapeSekil;

    GameObject[] yerlesmeEfektleri;
    
    void Awake() 
    {
        // Bloğun tüm parçalarını döngüye alarak Sorting Layer'ı atar
        // bu sayede şekillerin tilegroundun üstünde durmasını sağladık.
        foreach (Transform child in transform)
        {
            SpriteRenderer renderer = child.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                renderer.sortingLayerName = sortingLayerName;
            }
        }
    }

 // bunları game managerdan yapıcaz   private void Start()
    //{
   //     InvokeRepeating("AsagiHareket",0f,.25f);
      //  InvokeRepeating("SolaDon",0f,2f);
       //  StartCoroutine(HareketRoutine());
    //}
   // public string efektAdi = "Yerlesme";
    private void Start()
    {
        yerlesmeEfektleri = GameObject.FindGameObjectsWithTag("Yerlesme");
    }

    public void YerlesmeEfektiCikar()
    {
        int sayac = 0;
        foreach (Transform child in gameObject.transform)
        {
            if (yerlesmeEfektleri[sayac])
            {
                yerlesmeEfektleri[sayac].transform.position= new Vector3(child.position.x, child.position.y, 0f);
                ParticleManager particleManager= yerlesmeEfektleri[sayac].GetComponent<ParticleManager>();
                if (particleManager)
                {
                    particleManager.EfectPlay();
                }
            }
            sayac++;
        }
    }

    public void SolaHareket()
    {
        transform.Translate(Vector3.left,Space.World);
    }
    public void SagaHareket()
    {
        transform.Translate(Vector3.right,Space.World);
    }
    public void AsagiHareket()
    {
        transform.Translate(Vector3.down,Space.World);
    }
    public void YukariHareket()
    {
        transform.Translate(Vector3.up,Space.World);
    }

    public void SagaDon()
    {
        if (donebilirmi)
        {
            transform.Rotate(0,0,-90);
        }
    }
    public void SolaDon()
    {
        if (donebilirmi)
        {
            transform.Rotate(0,0,90);
        }
    }

    IEnumerator HareketRoutine()
    {
        while (true)
        {
            AsagiHareket();
            yield return new WaitForSeconds(.25f);
        }
    }

    public void SaatYonundeDonsunMu(bool saatYonu)
    {
        if (saatYonu)
        {
            SagaDon();
        }
        else
        {
            SolaDon();
        }
    }
    
}
