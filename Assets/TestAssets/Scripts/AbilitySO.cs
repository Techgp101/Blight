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

    Transform tr;
    Transform tr2;
    void Update()
    {

    }

    public string AbilityName { get => abilityName; set => abilityName = value; }
    public bool IsTargetingEnemies { get => isTargetingEnemies; set => isTargetingEnemies = value; }
    public bool IsOnArea { get => isOnArea; set => isOnArea = value; }

    public abstract void UseThisAbility(params Transform[] targets);
}
