using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Monster : Enemy
{
  public Monster(string name, List<string> skills = null, List<string> weaknesses = null) : base(name, skills, weaknesses) { }

  public override void Attack()
  {
    Debug.Log($"{Name} attacks with monster {Skills[0]}!");
  }

  public override void DefeatMessage()
  {
    Debug.Log($"{Name} had a monstrous defeat!");
  }
}