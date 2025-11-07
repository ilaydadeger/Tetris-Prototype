using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    [SerializeField] private Transform tilePrefeb;
    public int yukseklik = 22;
    public int genislik = 10;

    private Transform[,] izgara;

    public int tamamlananSatir = 0;

    public ParticleManager[] satirEfektleri = new ParticleManager[4];

    private void Awake()
    {
        izgara = new Transform[genislik, yukseklik];
       // print(izgara.Length);
    }

    private void Start()
    {
        BosKareleriOlusturFNC();
    }

    bool BoardIcindemi(int x, int y) //boarad sınnırlarına düşmesin diye
    {
        return (x >=0 && x < genislik && y >= 0);
    }

    bool KareDolumu(int x, int y, ShapeManager shape)
    {
        return (izgara[x, y] is not null && izgara[x, y].parent != shape.transform);
    }

    public bool GecerliPozisyondami(ShapeManager shape) //boarad sınnırlarına düşmesin diye
    {
        foreach (Transform child in shape.transform)
        {
            Vector2 pos = VectoruIntYap(child.position);
            if(!BoardIcindemi((int)pos.x,(int)pos.y))
            {
                return false;
            }

            if (pos.y < yukseklik)
            {
                if (KareDolumu((int)pos.x, (int)pos.y, shape))
                {
                    return false;
                }
            }

        }
        return true;
    }
    void BosKareleriOlusturFNC()
    {
        if (tilePrefeb != null)
        {
            for (int y = 0; y < yukseklik; y++)
            {
                for (int x = 0; x < genislik; x++)
                {
                    Transform tile= Instantiate(tilePrefeb, new Vector3(x,y,0), Quaternion.identity);
                    tile.name= "x"+ x.ToString()+" ,"+" y"+y.ToString();
                    tile.parent = this.transform;
                    //burayı ekledim
                    SpriteRenderer renderer = tile.GetComponent<SpriteRenderer>();
                    if (renderer != null)
                    {
                        renderer.sortingLayerName = "grid";
                    }
                }
            }
        }
        else
        {
            print(message:"tile prefeb eklenmedi.");
        }
      
    }

    public void SekliIzgaraIcineAl(ShapeManager shape)
    {
        if (shape is null)
            return;
        foreach (Transform child in shape.transform)
        {
            Vector2 pos= VectoruIntYap(child.position);
           // izgara[(int)pos.x,(int)pos.y] = child;
           // x ve y koordinatlarının ızgaranın sınırları içinde olup olmadığını kontrol et
           if (pos.x >= 0 && pos.x < genislik && pos.y >= 0 && pos.y < yukseklik)
           {
               izgara[(int)pos.x, (int)pos.y] = child;
           }
           else
           {
               // Hata tespiti için bu bloğu kullanabilirsiniz
               // Bu kısım, bloğun ızgaradan taşan bir parçasının olduğunu gösterir
               // Debug.LogError("Dizin sınırları aşıldı! x: " + pos.x + ", y: " + pos.y);
           }
        }
    }

    bool SatirTamamlandiMi(int y)
    {
        for (int x = 0; x < genislik; ++x)
        {
            if (izgara[x, y] == null)
            {
                return false;
            }
        }
        return true; 
    }

    void SatiriTemizle(int y)
    {
        for (int x = 0; x < genislik; ++x)
        {
            if (izgara[x, y] != null)
            {
                Destroy(izgara[x, y].gameObject);
            }

            izgara[x, y] = null;
        }
    }

    void BirSatirAsagiIndir(int y)
    {
        for (int x = 0; x < genislik; ++x)
        {
            if (izgara[x, y] != null)
            {
                izgara[x,y-1] = izgara[x,y];
                izgara[x,y] = null;
                izgara[x,y-1].position += Vector3.down;
            }
        }
    }

    void TumSatirlariAsagiIndir(int baslangic)
    {
        for (int i= baslangic; i < yukseklik; ++i)
        {
           BirSatirAsagiIndir(i);
        }
    }

    public IEnumerator TumSatirlariTemizle()
    {
        tamamlananSatir = 0;
        for (int y = 0; y < yukseklik; ++y)
        {
            if (SatirTamamlandiMi(y))
            {
                SatirEfektiniCalistir(tamamlananSatir,y);
                tamamlananSatir++;
            }
        }
        yield return new WaitForSeconds(0.5f);
        for (int y = 0; y < yukseklik; ++y)
        {
            if (SatirTamamlandiMi(y))
            {
                SatiriTemizle(y);
                TumSatirlariAsagiIndir(y+1);
                yield return new WaitForSeconds(0.2f);
                y--;
            }
        }
    }

    public bool DisariTastiMi(ShapeManager shape)
    {
        foreach (Transform child in shape.transform)
        {
            if (child.transform.position.y >= yukseklik - 1)
            {
                return true;
            }
        }
        return false;
    }
    Vector2 VectoruIntYap(Vector2 vector)
    {
        return new Vector2(Mathf.Round(vector.x), Mathf.Round(vector.y));  
    }

    void SatirEfektiniCalistir(int kacinciSatir,int y)
    {
        // if (satirEfekti)
        // {
        //     satirEfekti.transform.position = new Vector3(0, y, 0);
        //     satirEfekti.EfectPlay();
        // }
        if (satirEfektleri[kacinciSatir])
        {
            satirEfektleri[kacinciSatir].transform.position = new Vector3(0, y, 0);
            satirEfektleri[kacinciSatir].EfectPlay();
        }
    }
    
}
