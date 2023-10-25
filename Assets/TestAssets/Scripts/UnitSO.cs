using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Unit", menuName = "Unit")]
public class UnitSO : ScriptableObject
{
    [SerializeField] string unitName;
    [SerializeField] int idUnit;
    //public string description;

    //public loQueSea artwork;

    [SerializeField] int maxHealth;
    [SerializeField] int currentHealth;

    [SerializeField] int maxAttack;
    [SerializeField] int currentAttack;

    [SerializeField] int maxDefense;
    [SerializeField] int currentDefense;

    [SerializeField] List<AbilitySO> abilitiesList = new List<AbilitySO>();

    public string UnitName { get => unitName; set => unitName = value; }
    public int CurrentHealth { get => currentHealth; set => currentHealth = value; }
    public int CurrentAttack { get => currentAttack; set => currentAttack = value; }
    public List<AbilitySO> AbilitiesList { get => abilitiesList; set => abilitiesList = value; }

    public void PrintName()
    {
        Debug.Log(unitName);
    }

    public void OnAction()
    {
        abilitiesList[0].UseThisAbility();
    }
}
