using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
   public bool oyunDurduMu = false;

   public GameObject pausePanel;
   
   private GameManager gameManager;

   private void Awake()
   {
      gameManager = FindObjectOfType<GameManager>();
   }

   private void Start()
   {
      if(pausePanel)
         pausePanel.SetActive(false);
   }

   private void Update() //esc ile pause panelini açıp kapama
   {
      if (Input.GetKeyDown(KeyCode.Escape))
         PausePanelAcKapa();
   }

   public void PausePanelAcKapa()
   {
      if (gameManager.gameOver)
         return;
     
      oyunDurduMu = !oyunDurduMu;

      if (pausePanel)
      {
         pausePanel.SetActive(oyunDurduMu);
         if (SoundManager.instance)
         {
            SoundManager.instance.SesEfektiCikar(0);
            Time.timeScale = (oyunDurduMu) ? 0 : 1;
         }
      }
   }

   public void YenidenOyna()
   {
      Time.timeScale = 1;
      SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
   }
}
