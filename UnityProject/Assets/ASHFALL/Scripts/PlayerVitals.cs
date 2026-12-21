using System;
using UnityEngine;
namespace Ashfall {
 [Serializable] public sealed class PlayerVitals {
  [SerializeField] private int maxHealth=1000,maxMana=600,health=1000,mana=600;
  public int Health=>health; public int MaxHealth=>maxHealth; public int Mana=>mana; public int MaxMana=>maxMana;
  public event Action Changed;
  public void Damage(int amount){health=Mathf.Max(0,health-Mathf.Max(0,amount));Changed?.Invoke();}
  public bool SpendMana(int amount){if(amount<0||mana<amount)return false;mana-=amount;Changed?.Invoke();return true;}
  public void RestoreHealth(int amount){health=Mathf.Min(maxHealth,health+Mathf.Max(0,amount));Changed?.Invoke();}
  public void RestoreMana(int amount){mana=Mathf.Min(maxMana,mana+Mathf.Max(0,amount));Changed?.Invoke();}
 }
}
