using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unit : MonoBehaviour
{
    [SerializeField] string unitName;
    [SerializeField] int unitLevel;

    [SerializeField] int damage;

    [SerializeField] int currentAttack;
    [SerializeField] int initialAttack;

    [SerializeField] int currentHP;
    [SerializeField] int maxHP;

    [SerializeField] int currentDefense;
    [SerializeField] int initialDefense;

    [SerializeField] int currentSpeed;
    [SerializeField] int initialSpeed;

    [SerializeField] List<AbilitySO> abilitiesList = new List<AbilitySO>();

    [SerializeField] Transform enemyTr, enemyTr2, enemyTr3, enemyTr4;
    [SerializeField] Transform playerTr, playerTr2, playerTr3, playerTr4;

    [SerializeField] CombatManager combatManager;

    public string UnitName { get => unitName; set => unitName = value; }
    public int UnitLevel { get => unitLevel; set => unitLevel = value; }
    public int Damage { get => damage; set => damage = value; }
    public int MaxHP { get => maxHP; set => maxHP = value; }
    public int CurrentHP { get => currentHP; set => currentHP = value; }
    public List<AbilitySO> AbilitiesList { get => abilitiesList; set => abilitiesList = value; }

    private void Awake()
    {
        
    }
    public bool TakeDamage(int damage)
    {
        //CurrentHP -= damage;

        //if(CurrentHP <= 0 )
        //{
        //    return true;
        //}
        //else
        //    return false;
        return false;
    }

    public void OnAction()
    {
        int usedAbilityIndex = Random.Range(0, abilitiesList.Count);
        //abilitiesList[usedAbilityIndex].UseThisAbility(enemyTr, enemyTr2, enemyTr3, enemyTr4);
        //abilitiesList[usedAbilityIndex].UseThisAbility(targets);
        if(abilitiesList[usedAbilityIndex].IsOffensive)
        {
            if(abilitiesList[usedAbilityIndex].IsOnArea)
            {
                abilitiesList[usedAbilityIndex].UseThisAbility(playerTr, playerTr2, playerTr3, playerTr4);
            }
            else
            {
                int targetIndex = Random.Range(0, combatManager.MaxPlayerUnits);
                switch(targetIndex)
                {
                    case 0:
                        abilitiesList[usedAbilityIndex].UseThisAbility(playerTr);
                    break;
                    case 1:
                        abilitiesList[usedAbilityIndex].UseThisAbility(playerTr2);
                    break;
                    case 2:
                        abilitiesList[usedAbilityIndex].UseThisAbility(playerTr3);
                    break;
                    case 3:
                        abilitiesList[usedAbilityIndex].UseThisAbility(playerTr4);
                    break;
                }
            }
        }
        else
        {
            if (abilitiesList[usedAbilityIndex].IsOnArea)
            {
                abilitiesList[usedAbilityIndex].UseThisAbility(enemyTr, enemyTr2, enemyTr3, enemyTr4);
            }
            else
            {
                int targetIndex = Random.Range(0, combatManager.MaxEnemyUnits);
                switch (targetIndex)
                {
                    case 0:
                        abilitiesList[usedAbilityIndex].UseThisAbility(enemyTr);
                        break;
                    case 1:
                        abilitiesList[usedAbilityIndex].UseThisAbility(enemyTr2);
                        break;
                    case 2:
                        abilitiesList[usedAbilityIndex].UseThisAbility(enemyTr3);
                        break;
                    case 3:
                        abilitiesList[usedAbilityIndex].UseThisAbility(enemyTr4);
                        break;
                }
            }
        }
       // abilitiesList[usedAbilityIndex].UseThisAbility();
    }
}
