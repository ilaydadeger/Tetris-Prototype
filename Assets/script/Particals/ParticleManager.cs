using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleManager : MonoBehaviour
{
   public ParticleSystem[] tumEfektler;
   

   private void Start()
   {
      tumEfektler= GetComponentsInChildren<ParticleSystem>();
   }

   public void EfectPlay()
   {
      foreach (ParticleSystem efect in tumEfektler)
      {
         efect.Stop();
         efect.Play();
      }
   }
}
