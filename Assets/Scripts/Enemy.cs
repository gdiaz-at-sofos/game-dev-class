using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy
{
  public string Name { get; set; }
  public List<string> Skills { get; set; }
  public List<string> Weaknesses { get; set; }

  public Enemy(string name, List<string> skills = null, List<string> weaknesses = null)
  {
    Name = name;
    Skills = skills ?? new List<string>();
    Weaknesses = weaknesses ?? new List<string>();
  }

  public virtual void Attack()
  {
    Debug.Log($"{Name} attacks with {Skills[0]}!");
  }

  public virtual void DefeatMessage()
  {
    Debug.Log($"{Name} has been defeated!");
  }

  public void AddSkill(string skill)
  {
    Skills.Add(skill);
  }

  public void AddWeakness(string weakness)
  {
    Weaknesses.Add(weakness);
  }

  public void ShowSkills()
  {
    Debug.Log($"Skills of {Name}:");
    if (Skills.Count == 0)
    {
      Debug.Log("- None");
    }
    else
    {
      foreach (var skill in Skills)
      {
        Debug.Log($"- {skill}");
      }
    }
  }

  public void ShowWeaknesses()
  {
    Debug.Log($"Weaknesses of {Name}:");
    if (Weaknesses.Count == 0)
    {
      Debug.Log("- None");
    }
    else
    {
      foreach (var weakness in Weaknesses)
      {
        Debug.Log($"- {weakness}");
      }
    }
  }
}
