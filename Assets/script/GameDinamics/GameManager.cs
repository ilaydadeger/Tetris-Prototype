using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
using DG.Tweening;
public class GameManager : MonoBehaviour
{
    //public ekleyip başına
     SpawnerManager spawner;
     BoardManager board;// YADA etikerine göre de aratabilirdik.

     private ShapeManager aktifSekil;
     
     [Header("Sayaçlar")]
     [Range(0.02f,1f)]
     [SerializeField] private float asagiInmeSuresi = .5f;
     private float asagiInmeSayac;
     private float asagiInmeLevelSayac;
     [Range(0.02f,1f)]
     [SerializeField] private float sagSolTusaBasmaSuresi = 0.25f;
     private float sagSolTusaBasmaSayac;
     [Range(0.02f,1f)]
     [SerializeField] private float sagSolDonmeSuresi = 0.25f;
     private float sagSolDonmeSayac;
     [Range(0.02f,1f)]
     [SerializeField] private float asagiTusaBasmaSuresi = 0.25f;
     private float asagiTusaBasmaSayac;

     public bool gameOver = false;

     public bool saatYonuMu = true;
     public IconAcKapaManager rotateIcon;

     public GameObject gameOverPanel;
     
     private ScoreManager scoreManager;
     
     private TakipShapeManager takipShape;
     
     private ShapeManager eldekiSekil;
     public Image eldekiSekilImage;
     bool eldekiDegistirilebilirMi = true;

     private bool hareketEtsinMi = true;
     
     public ParticleManager[] seviyeAtlamaEfektleri = new ParticleManager[5];
     public ParticleManager[] gameOverEfektleri = new ParticleManager[5];

     private void Awake()
     {
         //SpawnerManager spawner;
         //BoardManager board;
         // private void Start(){ spawner = GameObject.FindGameObjectWithTag("Spawner").GetComponent<SpawnerManager>();
         //YADA TİPİNE göre de aratabilğiriz.
         board = GameObject.FindObjectOfType<BoardManager>();
         spawner = GameObject.FindObjectOfType<SpawnerManager>();
         scoreManager= GameObject.FindObjectOfType<ScoreManager>();
         takipShape= GameObject.FindObjectOfType<TakipShapeManager>();
     }

     //private void Start()
     //{
       //  OyunaBasla();
     //}

     public void OyunaBasla()
     {
         if (spawner)
         {
             spawner.HepsiniNullYap();
             
             if (aktifSekil == null)
             {
                 aktifSekil = spawner.SekilOlustur();
                 aktifSekil.transform.position = VectoruIntYap(aktifSekil.transform.position);
             }

             if (aktifSekil)
             {
                 aktifSekil.transform.localScale =Vector3.zero;
                 hareketEtsinMi = false;
                 aktifSekil.transform.DOScale(1, .5f).SetEase(Ease.OutBack).OnComplete(()=>hareketEtsinMi=true);
             }

             if (eldekiSekil == null)
             {
                 eldekiSekil = spawner.EldekiShapeOlustur();

                 if (eldekiSekil.name == aktifSekil.name)
                 {
                     Destroy(eldekiSekil.gameObject);
                     eldekiSekil = spawner.EldekiShapeOlustur();
                 }
                 eldekiSekilImage.sprite = eldekiSekil.shapeSekil;
                 eldekiSekilImage.GetComponent<CanvasGroup>().alpha = 1f;
                 eldekiSekil.gameObject.SetActive(false);
             }
         }

         if (gameOverPanel)
         {
             gameOverPanel.SetActive(false);
         }

         asagiInmeLevelSayac = asagiInmeSuresi;
     }// en baştab oluşturulan şekiller için transform pozisyonları düzgün oluşsun diye.

     private void Update()
     {
         
         if (!board || !spawner || !aktifSekil || gameOver || !scoreManager || !hareketEtsinMi)
         {
             return;
         }

         GirisKontrol();
     }

     private void LateUpdate()
     {
         if (!board || !spawner || !aktifSekil || gameOver || !scoreManager|| !takipShape || !hareketEtsinMi)
         {
             return;
         }
         if (takipShape)
         {
             takipShape.TakipShapeOlustur(aktifSekil,board);
         }
     }

     void GirisKontrol()
     {
         //sağ tuşuna basılı tutuyosa
         if ((Input.GetKey("right") && Time.time> sagSolTusaBasmaSayac) || Input.GetKeyDown("right"))// sadece if (Input.GetKeyDown("right")) tuşa basıp çekiyosa
         {
             aktifSekil.SagaHareket();
             sagSolTusaBasmaSayac = Time.time + sagSolTusaBasmaSuresi;//sağ tuşuna basılı tutuyosa
             if (!board.GecerliPozisyondami(aktifSekil))
             {
                 SoundManager.instance.SesEfektiCikar(1);
                 aktifSekil.SolaHareket();
             }
             else
             {
                 SoundManager.instance.SesEfektiCikar(2);
             }
         }
         else if((Input.GetKey("left") && Time.time> sagSolTusaBasmaSayac) || Input.GetKeyDown("left"))// sadece if (Input.GetKeyDown("right")) tuşa basıp çekiyosa
         {
             aktifSekil.SolaHareket();
             sagSolTusaBasmaSayac = Time.time + sagSolTusaBasmaSuresi;//sol tuşuna basılı tutuyosa
             if (!board.GecerliPozisyondami(aktifSekil))
             {
                 SoundManager.instance.SesEfektiCikar(1);
                 aktifSekil.SagaHareket(); 
             }
             else
             {
                 SoundManager.instance.SesEfektiCikar(2);
             }
         }
         else if(Input.GetKeyDown("up") && Time.time> sagSolDonmeSayac)
         {
             aktifSekil.SagaDon();
             sagSolDonmeSayac = Time.time + sagSolDonmeSuresi;
             if (!board.GecerliPozisyondami(aktifSekil))
             {
                 SoundManager.instance.SesEfektiCikar(1);
                 aktifSekil.SolaDon(); 
             }
             else
             {
                 saatYonuMu = !saatYonuMu;
                 if (rotateIcon)
                 {
                     rotateIcon.IconAcKapat(saatYonuMu);
                 }
                 
                 SoundManager.instance.SesEfektiCikar(2);
             }
         }
         else if(((Input.GetKey("down") && Time.time> asagiTusaBasmaSayac)) || Time.time > asagiInmeSayac)// sadece if (Input.GetKeyDown("right")) tuşa basıp çekiyosa
         {
             asagiInmeSayac = Time.time + asagiInmeLevelSayac;
             asagiTusaBasmaSayac = Time.time + asagiTusaBasmaSuresi;
             if (aktifSekil) //boarad sınnırlarına düşmesin diye
             {
                 aktifSekil.AsagiHareket();

                 if (!board.GecerliPozisyondami(aktifSekil))
                 {
                     if (board.DisariTastiMi(aktifSekil))
                     {
                         aktifSekil.YukariHareket();
                         gameOver = true;
                         SoundManager.instance.SesEfektiCikar(5);

                         if (gameOverPanel)
                         {
                             StartCoroutine(GameOverRoutine());
                         }
                         
                         SoundManager.instance.SesEfektiCikar(5);
                     }
                     else
                     {
                         Yerleşti(); 
                     }
                   
                 }
             }
         }
         
     }

     void Yerleşti()
     {
         if (aktifSekil)
         {
             sagSolTusaBasmaSayac = Time.time;
             asagiTusaBasmaSayac = Time.time;
             sagSolDonmeSayac = Time.time;
         
             aktifSekil.YukariHareket();
             aktifSekil.YerlesmeEfektiCikar();

             board.SekliIzgaraIcineAl(aktifSekil);
             SoundManager.instance.SesEfektiCikar(4);

             eldekiDegistirilebilirMi = true;

             if (spawner)
             {
                 aktifSekil = spawner.SekilOlustur();
             
                 if (aktifSekil)
                 {
                     aktifSekil.transform.localScale =Vector3.zero;
                     hareketEtsinMi = false;
                     aktifSekil.transform.DOScale(1, .5f).SetEase(Ease.OutBack).OnComplete(()=>hareketEtsinMi=true);
                 }
                 
                 eldekiSekil = spawner.EldekiShapeOlustur();

                 if (eldekiSekil.name == aktifSekil.name)
                 {
                     Destroy(eldekiSekil.gameObject);
                     eldekiSekil = spawner.EldekiShapeOlustur();
                     
                     eldekiSekilImage.sprite = eldekiSekil.shapeSekil;
                     eldekiSekil.gameObject.SetActive(false);
                 }
                 else
                 {
                     eldekiSekilImage.sprite = eldekiSekil.shapeSekil;
                     eldekiSekil.gameObject.SetActive(false);
                 }
             }

             if (takipShape)
             {
                 takipShape.ResetFnk();
             }
             StartCoroutine(board.TumSatirlariTemizle()) ;

             if (board.tamamlananSatir > 0)
             {
                 scoreManager.SatirSkoru(board.tamamlananSatir);

                 if (scoreManager.levelGecildiMi)
                 {
                     SoundManager.instance.SesEfektiCikar(6);
                     asagiInmeLevelSayac = asagiInmeSuresi - Mathf.Clamp(((float)scoreManager.level - 1) * .1f, 0.05f, 1f);

                     StartCoroutine(SeviyeGecRoutine());
                 }
                 else
                 {
                     if (board.tamamlananSatir > 1)
                     {
                         SoundManager.instance.VocalSesiCikar();
                     }
                 }
             
                 SoundManager.instance.SesEfektiCikar(3);//tamamlandı sesi
             }
         }
       
     }
     Vector2 VectoruIntYap(Vector2 vector)
     {
         return new Vector2(Mathf.Round(vector.x), Mathf.Round(vector.y));  
     }

     public void RotatinIconYonu()
     {
         saatYonuMu = !saatYonuMu;
         aktifSekil.SaatYonundeDonsunMu(saatYonuMu);

         if (!board.GecerliPozisyondami(aktifSekil))
         {
             aktifSekil.SaatYonundeDonsunMu(!saatYonuMu);
             SoundManager.instance.SesEfektiCikar(2);
         }
         else
         {
             if (rotateIcon)
             {
                 rotateIcon.IconAcKapat(saatYonuMu);
             }
             SoundManager.instance.SesEfektiCikar(1);
         }
     }

     public void EldekiSekliDegistir()
     {
         if (eldekiDegistirilebilirMi)
         {
             eldekiDegistirilebilirMi = false;
             aktifSekil.gameObject.SetActive(false);
             eldekiSekil.gameObject.SetActive(true);
             
             eldekiSekil.transform.position = aktifSekil.transform.position;

             aktifSekil = eldekiSekil;
         }

         if (takipShape)
         {
             takipShape.ResetFnk();
         }
     }

     IEnumerator SeviyeGecRoutine()
     {
         yield return new WaitForSeconds(.2f);
         int sayac = 0;
         while (sayac < seviyeAtlamaEfektleri.Length)
         {
             seviyeAtlamaEfektleri[sayac].EfectPlay();
             yield return new WaitForSeconds(.1f);
             sayac++;
         }
     }

     IEnumerator GameOverRoutine()
     {
         yield return new WaitForSeconds(.2f);
         int sayac = 0;
         while (sayac < seviyeAtlamaEfektleri.Length)
         {
             gameOverEfektleri[sayac].EfectPlay();
             yield return new WaitForSeconds(.1f);
             sayac++;
         }
         yield return new WaitForSeconds(1f);
         if (gameOverPanel)
         {
             gameOverPanel.transform.localScale = Vector3.zero;
             gameOverPanel.SetActive(true);

             gameOverPanel.transform.DOScale(1, .5f).SetEase(Ease.OutBack);
         }
     }
}

