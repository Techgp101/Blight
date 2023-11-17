using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "New Ability", menuName = "Ability")]
public abstract class AbilitySO : ScriptableObject
{
    [SerializeField] protected string abilityName;
    [SerializeField] protected string abilityDescription;
    [SerializeField] protected bool isTargetingEnemies;
    [SerializeField] protected bool isOnArea;
    [SerializeField] protected bool usesMana;
    [SerializeField] protected int manaCost;


    #region Encapsulation
    public string AbilityName { get => abilityName; set => abilityName = value; }
    public bool IsTargetingEnemies { get => isTargetingEnemies; set => isTargetingEnemies = value; }
    public bool IsOnArea { get => isOnArea; set => isOnArea = value; }
    protected bool UsesMana { get => usesMana; set => usesMana = value; }
    protected int ManaCost { get => manaCost; set => manaCost = value; }
    #endregion

    public abstract void UseThisAbility(Unit caster, params Transform[] targets);
}
