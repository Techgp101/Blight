using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyUnit : Unit
{
    [SerializeField] int givenExp;

    //[SerializeField] int myIndex;

    public int GivenExp { get => givenExp; set => givenExp = value; }
    //public int MyIndex { get => myIndex; set => myIndex = value; }

    public override void UseAbilityOnEnemies(CombatManager combatManager, List<AbilitySO> abilitiesList, int _usedAbilityIndex, int targetIndex, Transform tr, Transform tr2, Transform tr3, Transform tr4)
    {
        if (abilitiesList[_usedAbilityIndex].IsOnArea)
        {
            if (tr.GetComponent<Unit>().CurrentHP > 0)
            {
                tr.GetComponent<Unit>().TriggerDamageAnimation();
            }
            if (tr2.GetComponent<Unit>().CurrentHP > 0)
            {
                tr2.GetComponent<Unit>().TriggerDamageAnimation();
            }
            if (tr3.GetComponent<Unit>().CurrentHP > 0)
            {
                tr3.GetComponent<Unit>().TriggerDamageAnimation();
            }
            if (tr4.GetComponent<Unit>().CurrentHP > 0)
            {
                tr4.GetComponent<Unit>().TriggerDamageAnimation();
            }
            abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr, tr2, tr3, tr4);
        }
        else
        {
        Checkpoint:
            
            //targetIndex = Random.Range(0, combatManager.MaxPlayerUnits);

            switch (targetIndex)
            {
                case 0:
                    if (tr.GetComponent<Unit>().CurrentHP <= 0)
                    {
                        goto Checkpoint;
                    }
                    if (tr.GetComponent<Unit>().CurrentHP > 0)
                    {
                        tr.GetComponent<Unit>().TriggerDamageAnimation();
                    }
                    abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr);
                    break;
                case 1:
                    if (tr2.GetComponent<Unit>().CurrentHP <= 0)
                    {
                        goto Checkpoint;
                    }
                    if (tr2.GetComponent<Unit>().CurrentHP > 0)
                    {
                        tr2.GetComponent<Unit>().TriggerDamageAnimation();
                    }
                    abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr2);
                    break;
                case 2:
                    if (tr3.GetComponent<Unit>().CurrentHP <= 0)
                    {
                        goto Checkpoint;
                    }
                    if (tr3.GetComponent<Unit>().CurrentHP > 0)
                    {
                        tr3.GetComponent<Unit>().TriggerDamageAnimation();
                    }
                    abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr3);
                    break;
                case 3:
                    if (tr4.GetComponent<Unit>().CurrentHP <= 0)
                    {
                        goto Checkpoint;
                    }
                    if (tr4.GetComponent<Unit>().CurrentHP > 0)
                    {
                        tr4.GetComponent<Unit>().TriggerDamageAnimation();
                    }
                    abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr4);
                    break;
            }
        }
    }

    public override void UseAbilityOnAllies(CombatManager combatManager, List<AbilitySO> abilitiesList, int _usedAbilityIndex, int targetIndex, Transform tr, Transform tr2, Transform tr3, Transform tr4)
    {
        if (abilitiesList[_usedAbilityIndex].IsOnArea)
        {
            abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr, tr2, tr3, tr4);
        }
        else
        {
        Checkpoint:

            targetIndex = Random.Range(0, combatManager.MaxPlayerUnits);


            switch (targetIndex)
            {
                case 0:
                    if (tr.GetComponent<Unit>().CurrentHP <= 0)
                    {
                        goto Checkpoint;
                    }
                    abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr);
                    break;
                case 1:
                    if (tr2.GetComponent<Unit>().CurrentHP <= 0)
                    {
                        goto Checkpoint;
                    }
                    abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr2);
                    break;
                case 2:
                    if (tr3.GetComponent<Unit>().CurrentHP <= 0)
                    {
                        goto Checkpoint;
                    }
                    abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr3);
                    break;
                case 3:
                    if (tr4.GetComponent<Unit>().CurrentHP <= 0)
                    {
                        goto Checkpoint;
                    }
                    abilitiesList[_usedAbilityIndex].UseThisAbility(this, tr4);
                    break;
            }
        }
    }

    public override void UseItemOn(CombatManager combatManager, List<ItemSO> itemsList, int _usedAbilityIndex, int targetIndex, Transform tr, Transform tr2, Transform tr3, Transform tr4)
    {
        // EN teoria se puede quedar así pero si no rellenalo con lo de arriba con items list
    }
}
