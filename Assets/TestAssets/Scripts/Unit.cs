using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unit : MonoBehaviour
{
    [SerializeField] string unitName;
    [SerializeField] int unitLevel;

    [SerializeField] int damage;

    [SerializeField] int currentHP;
    [SerializeField] int maxHP;

    [SerializeField] int currentAttack;
    [SerializeField] int initialAttack;

    [SerializeField] int currentMagicPower;
    [SerializeField] int initialMagicPower;


    [SerializeField] int currentDefense;
    [SerializeField] int initialDefense;

    [SerializeField] int currentSpeed;
    [SerializeField] int initialSpeed;

    [SerializeField] List<AbilitySO> abilitiesList = new List<AbilitySO>();

    //[SerializeField] Transform enemyTr, enemyTr2, enemyTr3, enemyTr4;
    //[SerializeField] Transform playerTr, playerTr2, playerTr3, playerTr4;

    [SerializeField] CombatManager combatManager;

    public string UnitName { get => unitName; set => unitName = value; }
    public int UnitLevel { get => unitLevel; set => unitLevel = value; }
    public int Damage { get => damage; set => damage = value; }
    public int CurrentHP { get => currentHP; set => currentHP = value; }
    public int InitialAttack { get => initialAttack; set => initialAttack = value; }
    public int CurrentAttack { get => currentAttack; set => currentAttack = value; }
    public int InitialMagicPower { get => initialMagicPower; set => initialMagicPower = value; }
    public int CurrentMagicPower { get => currentMagicPower; set => currentMagicPower = value; }
    public int InitialDefense { get => initialDefense; set => initialDefense = value; }
    public int CurrentDefense { get => currentDefense; set => currentDefense = value; }
    public int InitialSpeed { get => initialSpeed; set => initialSpeed = value; }
    public int CurrentSpeed { get => currentSpeed; set => currentSpeed = value; }
    public int MaxHP { get => maxHP; set => maxHP = value; }
    public List<AbilitySO> AbilitiesList { get => abilitiesList; set => abilitiesList = value; }

    private void Start()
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

    public void OnAction(Transform _enemyTr, Transform _enemyTr2, Transform _enemyTr3, Transform _enemyTr4, Transform _playerTr, Transform _playerTr2, Transform _playerTr3, Transform _playerTr4)
    {
        int usedAbilityIndex = Random.Range(0, abilitiesList.Count);
        usedAbilityIndex = 1;
        if(abilitiesList[usedAbilityIndex].IsTargetingEnemies)
        {
            UseAbilityOn(usedAbilityIndex, _playerTr, _playerTr2, _playerTr3, _playerTr4);           
        }
        else
        {           
            UseAbilityOn(usedAbilityIndex, _enemyTr, _enemyTr2, _enemyTr3, _enemyTr4);
        }
    }

    void UseAbilityOn(int _usedAbilityIndex, Transform tr, Transform tr2, Transform tr3, Transform tr4)
    {
        if (abilitiesList[_usedAbilityIndex].IsOnArea)
        {
            abilitiesList[_usedAbilityIndex].UseThisAbility(tr, tr2, tr3, tr4);
        }
        else
        {
            int targetIndex = Random.Range(0, combatManager.MaxPlayerUnits);
            switch (targetIndex)
            {
                case 0:
                    abilitiesList[_usedAbilityIndex].UseThisAbility(tr);
                    break;
                case 1:
                    abilitiesList[_usedAbilityIndex].UseThisAbility(tr2);
                    break;
                case 2:
                    abilitiesList[_usedAbilityIndex].UseThisAbility(tr3);
                    break;
                case 3:
                    abilitiesList[_usedAbilityIndex].UseThisAbility(tr4);
                    break;
            }
        }
    }

}
