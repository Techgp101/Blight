using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyUnit : Unit
{
    [SerializeField] int givenExp;

    public int GivenExp { get => givenExp; set => givenExp = value; }

    public override void UseAbilityOn(CombatManager combatManager, List<AbilitySO> abilitiesList, int _usedAbilityIndex, int targetIndex, Transform tr, Transform tr2, Transform tr3, Transform tr4)
    {
        if (abilitiesList[_usedAbilityIndex].IsOnArea)
        {
            abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr, tr2, tr3, tr4);
        }
        else
        {
            targetIndex = Random.Range(0, combatManager.MaxPlayerUnits);
            
            switch (targetIndex)
            {
                case 0:
                    abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr);
                    break;
                case 1:
                    abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr2);
                    break;
                case 2:
                    abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr3);
                    break;
                case 3:
                    abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr4);
                    break;
            }
        }
    }
}
