using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unit : MonoBehaviour
{
    [SerializeField] string unitName;
    [SerializeField] int unitLevel;

    [SerializeField] int damage;

    [SerializeField] int maxHP;
    [SerializeField] int currentHP;
    [SerializeField] List<AbilitySO> abilitiesList = new List<AbilitySO>();

    [SerializeField] Transform enemyPrueba;

    public string UnitName { get => unitName; set => unitName = value; }
    public int UnitLevel { get => unitLevel; set => unitLevel = value; }
    public int Damage { get => damage; set => damage = value; }
    public int MaxHP { get => maxHP; set => maxHP = value; }
    public int CurrentHP { get => currentHP; set => currentHP = value; }
    public List<AbilitySO> AbilitiesList { get => abilitiesList; set => abilitiesList = value; }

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
        abilitiesList[0].UseThisAbility(enemyPrueba);
    }
}
