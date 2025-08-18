using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Alien : Enemy
{
  public Alien(string name, List<string> skills = null, List<string> weaknesses = null) : base(name, skills, weaknesses) { }

  public override void Attack()
  {
    Debug.Log($"{Name} attacks with alien {Skills[0]}!");
  }

  public override void DefeatMessage()
  {
    Debug.Log($"{Name} has been alien-ated!");
  }
}
