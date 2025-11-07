using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Random = UnityEngine.Random;


public class SpawnerManager : MonoBehaviour
{
  //7 elemandan birini seçerek rastgele fırlatıcaz.
  [SerializeField] private ShapeManager[] tumSekiller;

  [SerializeField] private Image[] sekilImages = new Image[2];
  
  private ShapeManager[] siradakiSekiller = new ShapeManager[2];

 // private void Start()
 // {SekilOlustur(); }

 
  public ShapeManager SekilOlustur()
  {
    //int randomSekil = Random.Range(0, tumSekiller.Length);
   // ShapeManager sekil = Instantiate(tumSekiller[randomSekil],transform.position,Quaternion.identity) as  ShapeManager;
    ShapeManager sekil = null;

    sekil = SiradakiSekliAl();
    sekil.gameObject.SetActive(true);
    sekil.transform.position = transform.position;
    
    if (sekil is not null)
    {
      return sekil; 
    }
    else
    {
      print("dizi boş");
      return null; 
    }
  }

  

  public void HepsiniNullYap()
  {
    for (int i = 0; i < siradakiSekiller.Length; i++)
    {
      siradakiSekiller[i] = null;
    }
    SirayiDoldur();
  }

  void SirayiDoldur()
  {
    for (int i = 0; i < siradakiSekiller.Length; i++)
    {
      if (!siradakiSekiller[i])
      {
        siradakiSekiller[i] = Instantiate(RastgeleSekilOlustur(),transform.position,Quaternion.identity)as ShapeManager;
        siradakiSekiller[i].gameObject.SetActive(false);
        sekilImages[i].sprite = siradakiSekiller[i].shapeSekil;
      }
    }

    StartCoroutine(SekilImageAcRoutine());
  }

  IEnumerator SekilImageAcRoutine() //sonraki şekil için efekt
  {
    for (int i = 0; i < sekilImages.Length; i++)
    {
      sekilImages[i].GetComponent<CanvasGroup>().alpha = 0f;
      sekilImages[i].GetComponent<RectTransform>().localScale = Vector3.zero;
    }
    yield return new WaitForSeconds(.1f);

    int sayac = 0;
    while (sayac < sekilImages.Length)
    {
      sekilImages[sayac].GetComponent<CanvasGroup>().DOFade(1, .6f);
      sekilImages[sayac].GetComponent<RectTransform>().DOScale(1,.6f).SetEase(Ease.OutBack);
      sayac++;
      yield return new WaitForSeconds(.4f);
    }
   
  }
  ShapeManager RastgeleSekilOlustur()
  {
    int randomSekil = Random.Range(0, tumSekiller.Length);

    if (tumSekiller[randomSekil])
    {
      return tumSekiller[randomSekil];
    }
    else
    {
      return null;
    }
  }

  ShapeManager SiradakiSekliAl()
  {
    ShapeManager sonrakiSekil = null;
    if (siradakiSekiller[0])
    {
      sonrakiSekil = siradakiSekiller[0];
    }

    for (int i = 1; i < siradakiSekiller.Length; i++)
    {
      siradakiSekiller[i-1]= siradakiSekiller[i];
      sekilImages[i-1].sprite=  siradakiSekiller[i-1].shapeSekil;
    }
    siradakiSekiller[siradakiSekiller.Length-1] = null;
    
    SirayiDoldur();
    return sonrakiSekil;
  }

  public ShapeManager EldekiShapeOlustur()
  {
    ShapeManager eldekiSekil = null;
    eldekiSekil=Instantiate(RastgeleSekilOlustur(),transform.position,Quaternion.identity)as ShapeManager;
    eldekiSekil.transform.position=transform.position;
    return eldekiSekil;
  }
}
