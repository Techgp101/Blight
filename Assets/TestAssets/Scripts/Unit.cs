using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unit : MonoBehaviour
{
    public string unitName;
    public int unitLevel;

    public float damage;

    public float maxHP;
    private float currentHP;
    [SerializeField] List<AbilitySO> abilitiesList = new List<AbilitySO>();

    public float CurrentHP { get => CurrentHP; set => CurrentHP = value; }
    public List<AbilitySO> AbilitiesList { get => abilitiesList; set => abilitiesList = value; }

    public bool TakeDamage(float damage)
    {
        CurrentHP -= damage;

        if(CurrentHP <= 0 )
        {
            return true;
        }
        else
            return false;
    }

    public void OnAction()
    {
        abilitiesList[0].UseThisAbility();
    }
}
