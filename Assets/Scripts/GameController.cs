using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
  void Start()
  {
    // Create instances of Enemies
    Alien zergling = new Alien("Zergling");
    Monster abomination = new Monster("Abomination");

    // Add skills
    zergling.AddSkill("Bite");
    zergling.AddSkill("Burrow");
    abomination.AddSkill("Acid Spit");
    abomination.AddSkill("Regeneration");

    // Add weaknesses
    zergling.AddWeakness("Fire");
    zergling.AddWeakness("Anti-Personnel Rounds");
    abomination.AddWeakness("Fire");
    abomination.AddWeakness("Anti-Armour Rounds");

    // Show skills
    zergling.ShowSkills();
    abomination.ShowSkills();

    // Show weaknesses
    zergling.ShowWeaknesses();
    abomination.ShowWeaknesses();

    // Enemy attacks
    zergling.Attack();
    abomination.Attack();

    // Enemy defeats
    zergling.DefeatMessage();
    abomination.DefeatMessage();
  }
}
