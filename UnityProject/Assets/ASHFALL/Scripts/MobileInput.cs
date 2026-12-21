using System;
using UnityEngine;
namespace Ashfall {
 public static class MobileInput {
  public static Vector2 Move { get; set; }
  public static event Action AttackPressed, SkillPressed, PotionPressed;
  public static void Attack() => AttackPressed?.Invoke();
  public static void Skill() => SkillPressed?.Invoke();
  public static void Potion() => PotionPressed?.Invoke();
 }
}
